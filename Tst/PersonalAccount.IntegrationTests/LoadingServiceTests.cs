using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using NUnit.Framework;
using PersonalAccount.Common.Core;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.IntegrationTests;

/// <summary>
/// Набор тестов для проверки работы Push API
/// </summary>
public class LoadingServiceTests
{
    private readonly HttpClient _httpClient;
    private readonly Guid _companyId;
    private const string _apiBaseUrl = "http://localhost:8000";

    public LoadingServiceTests()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(_apiBaseUrl) };
        // Используем существующую компанию из базы данных
        _companyId = Guid.Parse("14e54725-0efc-42b8-a27d-a84f9a7257c5");
    }

    /// <summary>
    /// Проверить сохранение транзакций через API Push
    /// </summary>
    [Test]
    public async Task Push_TransactionsApi_SaveTransactions()
    {
        // Подготовка
        var transactions = new List<JournalRowDto>
        {
            new JournalRowDto
            {
                Code = 1,
                TypeCode = 101,
                ReceiptNumber = 1001,
                ProductCode = 1,
                NomenclatureName = "Товар 1",
                CategoryCode = 1,
                CategoryName = "Категория 1",
                EmploeeCode = 1,
                EmploeeName = "Иванов И.И.",
                Period = DateTime.UtcNow,
                Quantity = 2,
                Price = 100,
                Discount = 10
            },
            new JournalRowDto
            {
                Code = 2,
                TypeCode = 101,
                ReceiptNumber = 1002,
                ProductCode = 2,
                NomenclatureName = "Товар 2",
                CategoryCode = 1,
                CategoryName = "Категория 1",
                EmploeeCode = 1,
                EmploeeName = "Иванов И.И.",
                Period = DateTime.UtcNow,
                Quantity = 1,
                Price = 200,
                Discount = 0
            }
        };

        var request = new
        {
            companyId = _companyId,
            transactions = transactions
        };

        // Действие
        var response = await _httpClient.PostAsJsonAsync("/api/transactions", request);

        // Проверка
        Assert.That(response.IsSuccessStatusCode, Is.True, $"Expected success but got {response.StatusCode}");
    }

    /// <summary>
    /// Проверить сохранение пустого списка транзакций
    /// </summary>
    [Test]
    public async Task Push_TransactionsApi_EmptyTransactions_ReturnsBadRequest()
    {
        // Подготовка
        var request = new
        {
            companyId = _companyId,
            transactions = Array.Empty<JournalRowDto>()
        };

        // Действие
        var response = await _httpClient.PostAsJsonAsync("/api/transactions", request);

        // Проверка
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
    }

    /// <summary>
    /// Проверить сохранение большого количества транзакций
    /// </summary>
    [Test]
    public async Task Push_TransactionsApi_ManyTransactions()
    {
        // Подготовка
        var transactions = new List<JournalRowDto>();
        for (int i = 0; i < 1000; i++)
        {
            transactions.Add(new JournalRowDto
            {
                Code = i + 100,
                TypeCode = 101,
                ReceiptNumber = 1000 + i,
                ProductCode = i % 10 + 1,
                NomenclatureName = $"Товар {i % 10 + 1}",
                CategoryCode = i % 3 + 1,
                CategoryName = $"Категория {i % 3 + 1}",
                EmploeeCode = i % 5 + 1,
                EmploeeName = $"Сотрудник {i % 5 + 1}",
                Period = DateTime.UtcNow.AddDays(-i),
                Quantity = (i % 5) + 1,
                Price = 100 + (i * 10),
                Discount = i % 3 == 0 ? 10 : 0
            });
        }

        var request = new
        {
            companyId = _companyId,
            transactions = transactions
        };

        // Действие
        var response = await _httpClient.PostAsJsonAsync("/api/transactions", request);

        // Проверка
        Assert.That(response.IsSuccessStatusCode, Is.True, $"Expected success but got {response.StatusCode}");
    }

    /// <summary>
    /// Пример запроса curl и ожидаемого ответа
    /// </summary>
    [Test]
    public async Task Push_TransactionsApi_CurlTest()
    {
        // Подготовка
        var request = new
        {
            companyId = _companyId,
            transactions = new[]
            {
                new JournalRowDto
                {
                    Code = 99999999,
                    TypeCode = 101,
                    ReceiptNumber = 1001,
                    ProductCode = 1,
                    NomenclatureName = "Товар 99999999",
                    CategoryCode = 1,
                    CategoryName = "Категория 1",
                    EmploeeCode = 1,
                    EmploeeName = "Иванов И.И.",
                    Period = DateTime.UtcNow,
                    Quantity = 1,
                    Price = 100,
                    Discount = 0
                }
            }
        };

        // Действие
        var response = await _httpClient.PostAsJsonAsync("/api/transactions", request);

        // Проверка
        Assert.That(response.IsSuccessStatusCode, Is.True);
        var content = await response.Content.ReadAsStringAsync();
        Assert.That(content, Does.Contain("\"success\":true"));
        Assert.That(content, Does.Contain("\"count\":1"));
    }
}
