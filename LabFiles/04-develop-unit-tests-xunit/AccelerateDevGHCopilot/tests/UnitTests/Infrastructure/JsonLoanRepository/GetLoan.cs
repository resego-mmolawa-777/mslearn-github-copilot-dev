using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;

    public GetLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        _configuration = new ConfigurationBuilder().Build();
        _jsonData = new JsonData(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns a loan when the loan ID is found")]
    public async Task GetLoan_ReturnsLoanWhenLoanIdIsFound()
    {
        // Arrange
        var loanId = 1;
        var expectedLoan = new Loan { Id = loanId };
        _mockLoanRepository.GetLoan(loanId).Returns(expectedLoan);
        _jsonData.Patrons = new List<Patron>();
        _jsonData.Loans = new List<Loan> { expectedLoan };
        _jsonData.BookItems = new List<BookItem>();

        // Act
        var expectedReturnLoan = await _mockLoanRepository.GetLoan(loanId);
        var actualReturnLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.NotNull(expectedReturnLoan);
        Assert.NotNull(actualReturnLoan);
        Assert.Equal(expectedReturnLoan.Id, actualReturnLoan.Id);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when the loan ID is not found")]
    public async Task GetLoan_ReturnsNullWhenLoanIdIsNotFound()
    {
        // Arrange
        var loanId = 999;
        _jsonData.Patrons = new List<Patron>();
        _jsonData.Loans = new List<Loan>();
        _jsonData.BookItems = new List<BookItem>();

        // Act
        var actualReturnLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.Null(actualReturnLoan);
    }
}
