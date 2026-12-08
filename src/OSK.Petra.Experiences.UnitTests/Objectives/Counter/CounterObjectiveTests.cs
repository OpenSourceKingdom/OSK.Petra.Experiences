using Moq;
using OSK.Petra.Experiences.Models;
using OSK.Petra.Experiences.Objectives.Counter;

namespace OSK.Petra.Experiences.UnitTests.Objectives.Counter;

public class CounterObjectiveTests
{
    #region Variables

    private readonly Mock<IObjectiveContext> _mockContext;
    private readonly CounterObjective _sut;

    #endregion

    #region Constructors

    public CounterObjectiveTests()
    {
        _mockContext = new Mock<IObjectiveContext>();
        _sut = new CounterObjective(CounterParameters.Goal("Leave 5", thresholdValue: 5, c =>
        {
            c.WithComparison(CountComparison.NotEqual);
        }));
    }

    #endregion

    #region ProcessEvent

    [Fact]
    public void ProcessEvent_NotEqualComparisonAndCountDiffersFromThreshold_ResolvesSatisfied()
    {
        // Arrange
        var mockEvent = new Mock<ICounterEvent>();
        mockEvent.Setup(m => m.Delta)
            .Returns(1);

        // Act
        _sut.ProcessEvent(_mockContext.Object, mockEvent.Object);

        // Assert
        _mockContext.Verify(m => m.Resolve(true), Times.Once);
        _mockContext.Verify(m => m.Resolve(false), Times.Never);
    }

    #endregion
}
