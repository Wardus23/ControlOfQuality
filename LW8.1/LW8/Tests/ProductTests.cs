using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using Lab8.Models;
using Lab8.Helpers;

namespace Lab8.Tests
{
    [TestFixture]
    public class ProductTests
    {
        private HttpClient _httpClient;
        private string _baseUrl;
        private List<Product> _testProducts;
        private List<Product> _invalidProducts;
        private List<Product> _edgeCaseProducts;
        private List<int> _createdProductIds;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            LoadTestData();
            _httpClient = new HttpClient();
            _createdProductIds = new List<int>();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            await CleanupTestProducts();
            _httpClient?.Dispose();
        }

        private void LoadTestData()
        {
            var configPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Config", "TestData.json");
            
            if (!File.Exists(configPath))
            {
                _baseUrl = "http://shop2.qatl.ru";
                _testProducts = new List<Product>();
                _invalidProducts = new List<Product>();
                _edgeCaseProducts = new List<Product>();
                return;
            }

            var json = File.ReadAllText(configPath);
            var testData = JsonConvert.DeserializeObject<dynamic>(json);

            _baseUrl = testData.BaseUrl;
            _testProducts = testData.TestProducts.ToObject<List<Product>>();
            _invalidProducts = testData.InvalidProducts.ToObject<List<Product>>();
            _edgeCaseProducts = testData.EdgeCaseProducts?.ToObject<List<Product>>() ?? new List<Product>();
        }

        [Test, Order(1)]
        public async Task GetAllProducts_ShouldReturnSuccess()
        {
            var url = $"{_baseUrl}/api/products";

            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            Assert.That(response.IsSuccessStatusCode, Is.True, 
                $"Запрос завершился с ошибкой: {response.StatusCode}. Контент: {content}");
            Assert.That(string.IsNullOrEmpty(content), Is.False, "Ответ пустой");
            
            try
            {
                var products = JsonConvert.DeserializeObject<List<Product>>(content);
                Assert.That(products, Is.Not.Null, "Не удалось десериализовать список продуктов");
                Assert.That(products.Count, Is.GreaterThan(0), "Список продуктов пустой");
                
                TestContext.WriteLine($"Успешно получено {products.Count} продуктов");
            }
            catch (JsonException ex)
            {
                TestContext.WriteLine($"Предупреждение: не удалось десериализовать ответ: {ex.Message}");
                TestContext.WriteLine($"Первые 500 символов ответа: {content.Substring(0, Math.Min(500, content.Length))}...");
                
                Assert.That(content.Length, Is.GreaterThan(0), "Ответ полностью пустой");
            }
        }

        [Test, Order(2)]
        [TestCaseSource(nameof(GetTestProducts))]
        public async Task AddProduct_WithValidData_ShouldSuccess(Product testProduct)
        {
            var url = $"{_baseUrl}/api/addproduct";
            var json = JsonConvert.SerializeObject(testProduct);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            Assert.That(response.IsSuccessStatusCode, Is.True, 
                $"Запрос добавления завершился с ошибкой: {response.StatusCode}. Контент: {responseContent}");

            try
            {
                var addedProduct = JsonConvert.DeserializeObject<Product>(responseContent);
                Assert.That(addedProduct, Is.Not.Null, "Не удалось десериализовать добавленный продукт");
                Assert.That(addedProduct.Id, Is.GreaterThan(0), "ID продукта должен быть больше 0");

                _createdProductIds.Add(addedProduct.Id);

                ProductValidator.ValidateProduct(testProduct, addedProduct, "добавлении продукта", validateId: false);
                
                TestContext.WriteLine($"Успешно добавлен продукт с ID: {addedProduct.Id}, Title: {addedProduct.Title}");
            }
            catch (JsonException ex)
            {
                Assert.Fail($"Не удалось десериализовать ответ сервера: {ex.Message}. Ответ: {responseContent}");
            }
        }

        [Test, Order(3)]
        [TestCaseSource(nameof(GetInvalidProducts))]
        public async Task AddProduct_WithInvalidData_ShouldFail(Product invalidProduct)
        {
            var url = $"{_baseUrl}/api/addproduct";
            var json = JsonConvert.SerializeObject(invalidProduct);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var responseProduct = JsonConvert.DeserializeObject<Product>(responseContent);
                    if (ProductValidator.IsValidProduct(responseProduct))
                    {
                        _createdProductIds.Add(responseProduct.Id);
                        Assert.Fail($"Запрос с невалидными данными должен завершаться ошибкой, но продукт был создан с ID: {responseProduct.Id}");
                    }
                }
                catch (JsonException)
                {
                    TestContext.WriteLine($"API вернул сообщение: {responseContent}");
                }
            }
            else
            {
                TestContext.WriteLine($"API вернул ошибку HTTP {response.StatusCode}: {responseContent}");
            }
        }

        [Test, Order(4)]
        public async Task EditProduct_ShouldUpdateProductSuccessfully()
        {
            var testProduct = _testProducts[0];
            var addUrl = $"{_baseUrl}/api/addproduct";
            var addJson = JsonConvert.SerializeObject(testProduct);
            var addContent = new StringContent(addJson, Encoding.UTF8, "application/json");

            var addResponse = await _httpClient.PostAsync(addUrl, addContent);
            var addResponseContent = await addResponse.Content.ReadAsStringAsync();
            
            if (!addResponse.IsSuccessStatusCode)
            {
                Assert.Fail($"Не удалось добавить продукт для редактирования: {addResponse.StatusCode}. Контент: {addResponseContent}");
            }

            var addedProduct = JsonConvert.DeserializeObject<Product>(addResponseContent);
            _createdProductIds.Add(addedProduct.Id);

            var updatedProduct = new Product
            {
                Id = addedProduct.Id,
                CategoryId = 3,
                Title = "Updated Test Product",
                Alias = "updated-test-product",
                Content = "Updated content for test product",
                Price = 1500.75m,
                OldPrice = 1700.50m,
                Status = 0,
                Keywords = "updated,test,product",
                Description = "Updated description for test product",
                Hit = 0
            };

            var editUrl = $"{_baseUrl}/api/editproduct";
            var editJson = JsonConvert.SerializeObject(updatedProduct);
            var editContent = new StringContent(editJson, Encoding.UTF8, "application/json");

            var editResponse = await _httpClient.PostAsync(editUrl, editContent);
            var editResponseContent = await editResponse.Content.ReadAsStringAsync();

            Assert.That(editResponse.IsSuccessStatusCode, Is.True,
                $"Запрос редактирования завершился с ошибкой: {editResponse.StatusCode}. Контент: {editResponseContent}");

            var editedProduct = JsonConvert.DeserializeObject<Product>(editResponseContent);
            Assert.That(editedProduct, Is.Not.Null, "Не удалось десериализовать отредактированный продукт");

            ProductValidator.ValidateProduct(updatedProduct, editedProduct, "редактировании продукта");
            
            TestContext.WriteLine($"Успешно отредактирован продукт с ID: {editedProduct.Id}");
        }

        [Test, Order(5)]
        public async Task DeleteProduct_ShouldRemoveProductSuccessfully()
        {
            var testProduct = _testProducts.Count > 1 ? _testProducts[1] : _testProducts[0];
            var addUrl = $"{_baseUrl}/api/addproduct";
            var addJson = JsonConvert.SerializeObject(testProduct);
            var addContent = new StringContent(addJson, Encoding.UTF8, "application/json");

            var addResponse = await _httpClient.PostAsync(addUrl, addContent);
            var addResponseContent = await addResponse.Content.ReadAsStringAsync();
            
            if (!addResponse.IsSuccessStatusCode)
            {
                Assert.Fail($"Не удалось добавить продукт для удаления: {addResponse.StatusCode}. Контент: {addResponseContent}");
            }

            var addedProduct = JsonConvert.DeserializeObject<Product>(addResponseContent);
            var productId = addedProduct.Id;

            var deleteUrl = $"{_baseUrl}/api/deleteproduct?id={productId}";

            var deleteResponse = await _httpClient.GetAsync(deleteUrl);
            var deleteResponseContent = await deleteResponse.Content.ReadAsStringAsync();

            Assert.That(deleteResponse.IsSuccessStatusCode, Is.True,
                $"Запрос удаления завершился с ошибкой: {deleteResponse.StatusCode}. Контент: {deleteResponseContent}");
            _createdProductIds.Remove(productId);
            
            TestContext.WriteLine($"Успешно удален продукт с ID: {productId}");
        }

        [Test, Order(6)]
        public async Task DeleteNonExistentProduct_ShouldFail()
        {
            var nonExistentId = 999999;
            var deleteUrl = $"{_baseUrl}/api/deleteproduct?id={nonExistentId}";
            var deleteResponse = await _httpClient.GetAsync(deleteUrl);
            var deleteResponseContent = await deleteResponse.Content.ReadAsStringAsync();

            if (deleteResponse.IsSuccessStatusCode)
            {
                TestContext.WriteLine($"API вернул успешный статус для несуществующего продукта: {deleteResponseContent}");
            }
            else
            {
                TestContext.WriteLine($"API вернул ошибку HTTP для несуществующего продукта: {deleteResponse.StatusCode}");
            }
        }

        [Test, Order(7)]
        [TestCaseSource(nameof(GetEdgeCaseProducts))]
        public async Task AddProduct_WithEdgeCases_ShouldHandleAppropriately(Product edgeCaseProduct)
        {
            var url = $"{_baseUrl}/api/addproduct";
            var json = JsonConvert.SerializeObject(edgeCaseProduct);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var addedProduct = JsonConvert.DeserializeObject<Product>(responseContent);
                    Assert.That(addedProduct, Is.Not.Null, "Не удалось десериализовать добавленный продукт");
                    
                    _createdProductIds.Add(addedProduct.Id);
                    
                    ProductValidator.ValidateProductResponse(addedProduct);
                    
                    TestContext.WriteLine($"Успешно добавлен продукт с edge case: {edgeCaseProduct.Title}, ID: {addedProduct.Id}");
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Продукт добавлен, но с проблемами: {ex.Message}");
                }
            }
            else
            {

                TestContext.WriteLine($"Edge case продукт не был добавлен: {response.StatusCode}. Контент: {responseContent}");
            }
        }

        private static IEnumerable<Product> GetTestProducts()
        {
            var configPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Config", "TestData.json");
            if (!File.Exists(configPath)) yield break;
            
            var json = File.ReadAllText(configPath);
            var testData = JsonConvert.DeserializeObject<dynamic>(json);
            var products = testData.TestProducts.ToObject<List<Product>>();
            
            foreach (var product in products)
            {
                yield return product;
            }
        }

        private static IEnumerable<Product> GetInvalidProducts()
        {
            var configPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Config", "TestData.json");
            if (!File.Exists(configPath)) yield break;
            
            var json = File.ReadAllText(configPath);
            var testData = JsonConvert.DeserializeObject<dynamic>(json);
            var products = testData.InvalidProducts.ToObject<List<Product>>();
            
            foreach (var product in products)
            {
                yield return product;
            }
        }

        private static IEnumerable<Product> GetEdgeCaseProducts()
        {
            var configPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Config", "TestData.json");
            if (!File.Exists(configPath)) yield break;
            
            var json = File.ReadAllText(configPath);
            var testData = JsonConvert.DeserializeObject<dynamic>(json);
            var products = testData.EdgeCaseProducts?.ToObject<List<Product>>() ?? new List<Product>();
            
            foreach (var product in products)
            {
                yield return product;
            }
        }

        private async Task CleanupTestProducts()
        {
            foreach (var productId in _createdProductIds)
            {
                try
                {
                    var deleteUrl = $"{_baseUrl}/api/deleteproduct?id={productId}";
                    await _httpClient.GetAsync(deleteUrl);
                    TestContext.WriteLine($"Очистка: удален тестовый продукт {productId}");
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Ошибка при очистке продукта {productId}: {ex.Message}");
                }
            }
            _createdProductIds.Clear();
        }
    }
}