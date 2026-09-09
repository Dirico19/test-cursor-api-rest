using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Behaviors;
using Dirico.Planner.Application.Results;
using FluentAssertions;
using FluentValidation;

namespace Dirico.Planner.Application.UnitTests.Behaviors;

public class ValidationBehaviorTests
{
    private sealed record TestRequest(string Name) : IRequest<bool>;

    private sealed record TestRequestResult(string Name) : IRequest<Result<bool>>;

    private sealed class TestRequestValidator : AbstractValidator<TestRequest>
    {
        public TestRequestValidator()
        {
            RuleFor(request => request.Name).NotEmpty();
        }
    }

    private sealed class TestRequestResultValidator : AbstractValidator<TestRequestResult>
    {
        public TestRequestResultValidator()
        {
            RuleFor(request => request.Name).NotEmpty();
        }
    }

    [Fact]
    public async Task Handle_ShouldCallNext_WhenRequestIsValid()
    {
        var behavior = new ValidationBehavior<TestRequest, bool>(new[] { new TestRequestValidator() });
        var request = new TestRequest("valid");

        var result = await behavior.Handle(request, () => Task.FromResult(true), CancellationToken.None);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldThrowInvalidOperationException_WhenRequestIsInvalid_AndHandlerDoesNotReturnResult()
    {
        var behavior = new ValidationBehavior<TestRequest, bool>(new[] { new TestRequestValidator() });
        var request = new TestRequest(string.Empty);

        await FluentActions.Invoking(() => behavior.Handle(request, () => Task.FromResult(true), CancellationToken.None))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailureResult_WhenRequestResultIsInvalid()
    {
        var behavior = new ValidationBehavior<TestRequestResult, Result<bool>>(new[] { new TestRequestResultValidator() });
        var request = new TestRequestResult(string.Empty);

        var result = await behavior.Handle(request, () => Task.FromResult(Result.Success(true)), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Code.Should().Be("Validation");
        result.Errors.Should().ContainKey("Name");
    }
}
