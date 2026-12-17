using System.Data;
using Entities;

namespace EntitiesTests;

[Entity]
public sealed class TestEntity
{
    [Parameter(DbType.AnsiString, 42)]
    public required string? Name { get; init; }

    public required int Age { get; init; }
}

public sealed class GenerateSourceTests
{
    [Fact]
    public void Test_AddParameters()
    {
        var parameters = new List<IDbDataParameter>();

        var mockParameterCollection = new Mock<IDataParameterCollection>();
        mockParameterCollection
            .Setup(pc => pc.Add(It.IsAny<IDbDataParameter>()))
            .Callback<object?>(p => parameters.Add((IDbDataParameter)p!))
            .Returns(0);

        var mockCommand = new Mock<IDbCommand>();
        mockCommand.Setup(c => c.CreateParameter()).Returns(() =>
        {
            var mockParameter = new Mock<IDbDataParameter>();
            mockParameter.SetupAllProperties();
            return mockParameter.Object;
        });
        mockCommand.SetupGet(c => c.Parameters).Returns(mockParameterCollection.Object);

        var command = mockCommand.Object;

        var entity = new TestEntity
        {
            Name = "Test",
            Age = 30
        };

        var result = entity.AddParameters(command);

        Assert.Same(command, result);
        Assert.Collection(
            parameters,
            name =>
            {
                Assert.Equal("Name", name.ParameterName);
                Assert.Equal(DbType.AnsiString, name.DbType);
                Assert.Equal(42, name.Size);
                Assert.Equal("Test", name.Value);
            },
            age =>
            {
                Assert.Equal("Age", age.ParameterName);
                Assert.Equal(DbType.Int32, age.DbType);
                Assert.Equal(30, age.Value);
            });
    }

    [Theory]
    [InlineData(ConnectionState.Open, 0)]
    [InlineData(ConnectionState.Closed, 1)]
    public void Test_Query(ConnectionState state, int expectedOpenCalls)
    {
        var mockConnection = new Mock<IDbConnection>();
        mockConnection.SetupGet(c => c.State).Returns(state);

        var mockDataReader = CreateDataReader(("Alice", 30), ("Bob", 25));

        var mockCommand = new Mock<IDbCommand>();
        mockCommand.SetupGet(c => c.Connection).Returns(mockConnection.Object);
        mockCommand.Setup(c => c.ExecuteReader()).Returns(mockDataReader.Object);

        var entities = TestEntity.Query(mockCommand.Object);

        Assert.Collection(
            entities,
            alice =>
            {
                Assert.Equal("Alice", alice.Name);
                Assert.Equal(30, alice.Age);
            },
            bob =>
            {
                Assert.Equal("Bob", bob.Name);
                Assert.Equal(25, bob.Age);
            });

        mockConnection.Verify(c => c.Open(), Times.Exactly(expectedOpenCalls));
        mockCommand.Verify(c => c.ExecuteReader(), Times.Once);
        mockDataReader.Verify(r => r.Dispose(), Times.Once);
    }

    [Fact]
    public void Test_Enumerate()
    {
        var mockDataReader = CreateDataReader(("Alice", 30), ("Bob", 25));

        var entities = TestEntity.Enumerate(mockDataReader.Object).ToList();

        Assert.Equal(2, entities.Count);
        Assert.Equal("Alice", entities[0].Name);
        Assert.Equal(30, entities[0].Age);
        Assert.Equal("Bob", entities[1].Name);
        Assert.Equal(25, entities[1].Age);
        mockDataReader.Verify(r => r.Read(), Times.Exactly(3));
    }

    [Fact]
    public void Test_Enumerate_Empty()
    {
        var mockDataReader = CreateDataReader();

        var entities = TestEntity.Enumerate(mockDataReader.Object);

        Assert.Empty(entities);
    }

    [Fact]
    public void Test_Create()
    {
        var mockDataRecord = new Mock<IDataRecord>();
        mockDataRecord.Setup(r => r["Name"]).Returns("Test");
        mockDataRecord.Setup(r => r["Age"]).Returns(30);

        var entity = TestEntity.Create(mockDataRecord.Object);

        Assert.Equal("Test", entity.Name);
        Assert.Equal(30, entity.Age);
    }

    private static Mock<IDataReader> CreateDataReader(params (string? Name, int Age)[] rows)
    {
        var index = -1;

        var mockDataReader = new Mock<IDataReader>();
        mockDataReader.Setup(r => r.Read()).Returns(() => ++index < rows.Length);
        mockDataReader.Setup(r => r["Name"]).Returns(() => rows[index].Name!);
        mockDataReader.Setup(r => r["Age"]).Returns(() => rows[index].Age);

        return mockDataReader;
    }
}