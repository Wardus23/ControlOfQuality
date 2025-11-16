using System;
using Lab8.Models;

namespace Lab8.Helpers
{
    public static class ProductValidator
    {
        public static void ValidateProduct(Product expected, Product actual, string operation, bool validateId = true)
        {
            var errors = new System.Collections.Generic.List<string>();

            if (validateId && expected.Id != 0 && expected.Id != actual.Id)
                errors.Add($"ID: ожидалось {expected.Id}, получено {actual.Id}");

            if (expected.CategoryId != actual.CategoryId)
                errors.Add($"CategoryId: ожидалось {expected.CategoryId}, получено {actual.CategoryId}");

            if (expected.Title != actual.Title)
                errors.Add($"Title: ожидалось '{expected.Title}', получено '{actual.Title}'");

            if (!string.IsNullOrEmpty(expected.Alias) && expected.Alias != actual.Alias)
                errors.Add($"Alias: ожидалось '{expected.Alias}', получено '{actual.Alias}'");

            if (expected.Content != actual.Content)
                errors.Add($"Content: ожидалось '{expected.Content}', получено '{actual.Content}'");

            if (Math.Abs(expected.Price - actual.Price) > 0.01m)
                errors.Add($"Price: ожидалось {expected.Price}, получено {actual.Price}");

            if (Math.Abs(expected.OldPrice - actual.OldPrice) > 0.01m)
                errors.Add($"OldPrice: ожидалось {expected.OldPrice}, получено {actual.OldPrice}");

            if (expected.Status != actual.Status)
                errors.Add($"Status: ожидалось {expected.Status}, получено {actual.Status}");

            if (expected.Keywords != actual.Keywords)
                errors.Add($"Keywords: ожидалось '{expected.Keywords}', получено '{actual.Keywords}'");

            if (expected.Description != actual.Description)
                errors.Add($"Description: ожидалось '{expected.Description}', получено '{actual.Description}'");

            if (expected.Hit != actual.Hit)
                errors.Add($"Hit: ожидалось {expected.Hit}, получено {actual.Hit}");

            if (errors.Count > 0)
            {
                throw new Exception($"Ошибка при {operation}:\n{string.Join("\n", errors)}");
            }
        }

        public static bool IsValidProduct(Product product)
        {
            return product.CategoryId >= 1 && product.CategoryId <= 15 &&
                   !string.IsNullOrEmpty(product.Title) &&
                   product.Price >= 0 &&
                   product.OldPrice >= 0 &&
                   (product.Status == 0 || product.Status == 1) &&
                   (product.Hit == 0 || product.Hit == 1);
        }

        public static void ValidateProductResponse(Product product)
        {
            var errors = new System.Collections.Generic.List<string>();

            if (product.Id <= 0)
                errors.Add("ID должен быть положительным числом");

            if (product.CategoryId < 1 || product.CategoryId > 15)
                errors.Add($"CategoryId должен быть от 1 до 15, получено {product.CategoryId}");

            if (string.IsNullOrEmpty(product.Title))
                errors.Add("Title не может быть пустым");

            if (string.IsNullOrEmpty(product.Alias))
                errors.Add("Alias не может быть пустым");

            if (product.Status != 0 && product.Status != 1)
                errors.Add($"Status должен быть 0 или 1, получено {product.Status}");

            if (product.Hit != 0 && product.Hit != 1)
                errors.Add($"Hit должен быть 0 или 1, получено {product.Hit}");

            if (errors.Count > 0)
            {
                throw new Exception($"Невалидный продукт в ответе API:\n{string.Join("\n", errors)}");
            }
        }
    }
}