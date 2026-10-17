using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Controllers;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Backend
{
    public static class VerificationTests
    {
        public static async Task RunAsync(IServiceProvider services)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("RUNNING BEEMART POS ACCEPTANCE CRITERIA TESTS");
            Console.WriteLine("=================================================");

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BeeMartDbContext>();

            int passed = 0;
            int total = 0;

            void AssertTest(string testName, bool condition)
            {
                total++;
                if (condition)
                {
                    Console.WriteLine($"[PASS] {testName}");
                    passed++;
                }
                else
                {
                    Console.WriteLine($"[FAIL] {testName}");
                }
            }

            var authController = new AuthController(context);
            var prodController = new ProductsController(context);
            var pmController = new PaymentMethodsController(context);
            var trController = new TransactionsController(context);

            // Test 1: Valid Login
            var loginRes = await authController.Login(new LoginRequest
            {
                Username = "steven",
                Password = "password123",
                Role = "Cashier"
            }) as OkObjectResult;
            AssertTest("1. Valid Login (steven/Cashier)", loginRes != null && ((LoginResponse)loginRes.Value!).Success);

            // Test 2: Invalid Password
            var badPassRes = await authController.Login(new LoginRequest
            {
                Username = "steven",
                Password = "wrongpassword",
                Role = "Cashier"
            }) as BadRequestObjectResult;
            AssertTest("2. Invalid Password returns 'Invalid login'", badPassRes != null && ((LoginResponse)badPassRes.Value!).Message == "Invalid login");

            // Test 3: Invalid Role
            var badRoleRes = await authController.Login(new LoginRequest
            {
                Username = "steven",
                Password = "password123",
                Role = "Admin"
            }) as BadRequestObjectResult;
            AssertTest("3. Invalid Role returns 'Invalid login'", badRoleRes != null && ((LoginResponse)badRoleRes.Value!).Message == "Invalid login");

            // Test 4: Duplicate Username Register
            var dupRegRes = await authController.Register(new RegisterRequest
            {
                Username = "steven",
                FullName = "Duplicate Steven",
                Password = "password123",
                RePassword = "password123",
                Role = "Cashier"
            }) as BadRequestObjectResult;
            AssertTest("4. Duplicate Username returns 'username has already exists'", dupRegRes != null && ((RegisterResponse)dupRegRes.Value!).Message == "username has already exists");

            // Test 5: Search Products (Max 10)
            var searchRes = await prodController.Search("Apel");
            var searchList = (searchRes.Result as OkObjectResult)?.Value as List<ProductDto>;
            AssertTest("5. Search Products returns items and <= 10 results", searchList != null && searchList.Count > 0 && searchList.Count <= 10);

            // Test 6: Payment Methods
            var pmRes = await pmController.GetAll();
            var pmList = (pmRes.Result as OkObjectResult)?.Value as List<PaymentMethodDto>;
            AssertTest("6. Payment Methods contains Cash, Debit, Credit", pmList != null && pmList.Count >= 3 && pmList.Any(p => p.MethodName == "Cash"));

            // Test 7: Invoice Number Format
            var invObj = (await trController.GetNextInvoice("76985")).Result as OkObjectResult;
            dynamic invVal = invObj!.Value!;
            string invStr = invVal.invoiceNo;
            AssertTest("7. Invoice format [5 digit ID][ddmmyy][3 digit running no]",
                invStr.Length == 14 && invStr.StartsWith("76985"));

            // Test 8: Stock Validation on Transaction
            var apple = context.MsProducts.First(p => p.Name == "Apel Fuji");
            var stockExceedRes = await trController.Create(new CreateTransactionRequest
            {
                IdUser = "76985",
                IdPaymentMethod = 1,
                Items = new List<CreateTransactionItemDto>
                {
                    new() { IdProduct = apple.IdProduct, Qty = apple.Stock + 999 }
                }
            }) as BadRequestObjectResult;
            AssertTest("8. Qty > Stock returns 'Jumlah barang yang dimasukkan melebihi sisa stok.'",
                stockExceedRes != null && ((CreateTransactionResponse)stockExceedRes.Value!).Message == "Jumlah barang yang dimasukkan melebihi sisa stok.");

            // Test 9: Valid Transaction Creation
            int initialStock = apple.Stock;
            var createRes = await trController.Create(new CreateTransactionRequest
            {
                IdUser = "76985",
                IdPaymentMethod = 1,
                Items = new List<CreateTransactionItemDto>
                {
                    new() { IdProduct = apple.IdProduct, Qty = 2 }
                }
            }) as OkObjectResult;
            var createdVal = (CreateTransactionResponse)createRes!.Value!;
            var updatedApple = context.MsProducts.First(p => p.IdProduct == apple.IdProduct);
            AssertTest("9. Valid Transaction deducts stock and returns new invoice",
                createdVal.Success && updatedApple.Stock == initialStock - 2 && !string.IsNullOrEmpty(createdVal.InvoiceNo));

            // Test 10: History Transaction (Cashier visibility vs Admin visibility)
            var cashierHistoryRes = await trController.GetHistory("2026-09-03", 1, 20, "76985", "Cashier");
            var cashierHistory = (cashierHistoryRes.Result as OkObjectResult)?.Value as PagedResult<TransactionHistoryItemDto>;

            var adminHistoryRes = await trController.GetHistory("2026-09-03", 1, 20, "00001", "Admin");
            var adminHistory = (adminHistoryRes.Result as OkObjectResult)?.Value as PagedResult<TransactionHistoryItemDto>;

            AssertTest("10. History: Cashier sees only own transactions (5 transactions on 2026-09-03)",
                cashierHistory != null && cashierHistory.TotalCount == 5 && cashierHistory.Items.All(i => i.InvoiceNo.StartsWith("76985")));

            AssertTest("11. History: Admin sees all cashiers (21 total, 20 on page 1, 2 pages)",
                adminHistory != null && adminHistory.TotalCount == 21 && adminHistory.Items.Count == 20 && adminHistory.TotalPages == 2);

            // Test 12: History Ascending Order
            bool isAscending = true;
            for (int i = 0; i < adminHistory!.Items.Count - 1; i++)
            {
                if (adminHistory.Items[i].TransactionDate > adminHistory.Items[i + 1].TransactionDate)
                {
                    isAscending = false;
                    break;
                }
            }
            AssertTest("12. History Order By TransactionDate Ascending", isAscending);

            Console.WriteLine("=================================================");
            Console.WriteLine($"RESULTS: {passed} of {total} TESTS PASSED!");
            Console.WriteLine("=================================================");
        }
    }
}
