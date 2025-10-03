using Application.Services;
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Moq;
using static System.Net.Mime.MediaTypeNames;

namespace UnitTests
{
    public class CustomerServiceTests
    {
        [Fact]
        public async Task AddAsync_Should_Create_New_Customer_When_Email_Not_Exists()
        {
            // Arrange
            var customerRepoMock = new Mock<ICustomerRepository>();
            var uowMock = new Mock<IUnitOfWork>();

            customerRepoMock
                .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);  // no existing user

            var service = new CustomerService(customerRepoMock.Object, uowMock.Object);

            var request = new Application.DTOs.Customer.CustomerDTOs.CustomerRequest
            (
                "Johnny Dagher", "j.dagher@scopsis.com", "123456", "01234567"
            );

            // Act
            var response = await service.AddAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal("j.dagher@scopsis.com", response.Email);
            customerRepoMock.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
            uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}