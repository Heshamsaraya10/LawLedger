using AutoFixture;
using AutoFixture.AutoMoq;
using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Services;
using Services.Abstractions;
using Shared.CaseDtos;
using Shared.Pagination;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace LawLedger.Tests.Services
{
    public class CaseServiceTests : AutoFixtureBase
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<ICaseRepository> _mockCaseRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IMessageService> _mockMessageService;
        private readonly CaseService _caseService;

        public CaseServiceTests()
        {
            _mockUnitOfWork = Fixture.Freeze<Mock<IUnitOfWork>>();
            _mockCaseRepository = Fixture.Freeze<Mock<ICaseRepository>>();
            _mockMapper = Fixture.Freeze<Mock<IMapper>>();
            _mockMessageService = Fixture.Freeze<Mock<IMessageService>>();

            _caseService = new CaseService(
                _mockUnitOfWork.Object,
                _mockMapper.Object,
                _mockMessageService.Object,
                _mockCaseRepository.Object
            );
        }

        [Fact]
        public async Task CreateCaseAsync_ShouldReturnFailure_WhenRequestIsNull()
        {
            //AAA
            //Arrange
            _mockMessageService.Setup(m => m.GetMessage("EmptyValue"))
                   .Returns("Empty value");

            // Act
            var result = await _caseService.CreateCaseAsync(null);

            // Assert
            Assert.False(result.result);
            Assert.Equal("Empty value", result.message);
        }

        [Fact]
        public async Task CreateCaseAsync_ShouldReturnFailure_WhenCaseExists()
        {
            //Arrange
            var request = new CaseDto { Title = "Test Case" };
            _mockCaseRepository.Setup(c => c.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Case, bool>>>()))
                             .ReturnsAsync(new Case());

            _mockMessageService.Setup(m => m.GetMessage("CaseExists")).Returns("Case already exists");

            // Act
            var result = await _caseService.CreateCaseAsync(request);

            // Assert
            Assert.False(result.result);
            Assert.Equal("Case already exists", result.message);

        }

        [Fact]
        public async Task DeleteCaseAsync_ShouldReturnFailure_WhenCaseNotFound()
        {
            // Arrange
            _mockCaseRepository.Setup(c => c.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Case, bool>>>()))
                   .ReturnsAsync((Case)null);

            _mockMessageService.Setup(m => m.GetMessage("ValueNotFound")).Returns("Not found");

            // Act
            var result = await _caseService.DeleteCaseAsync(1);

            // Assert
            Assert.False(result.result);
            Assert.Equal("Not found", result.message);
        }

        [Fact]
        public async Task DeleteCaseAsync_ShouldReturnSuccess_WhenCaseDeleted()
        {
            // Arrange
            var existingCase = new Case { Id = 1, IsDeleted = false };
            _mockCaseRepository.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Case, bool>>>()))
                   .ReturnsAsync(existingCase);

            _mockMessageService.Setup(m => m.GetMessage("DeleteSuccessfully")).Returns("Deleted successfully");

            // Act
            var result = await _caseService.DeleteCaseAsync(1);
            // Assert
            Assert.True(result.result);
            Assert.Equal("Deleted successfully", result.message);
            Assert.True(existingCase.IsDeleted);
            _mockCaseRepository.Verify(r => r.Update(existingCase), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

    }
}
    

