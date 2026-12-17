using System.Data;
using Entities;

namespace EntitiesTests;

public class AddSourceTests
{
    [Fact]
    public void Test_EntityAttribute()
    {
        var attribute = new EntityAttribute();

        var usage = Assert.Single(typeof(EntityAttribute).GetCustomAttributes(typeof(AttributeUsageAttribute), false));

        Assert.NotNull(attribute);
        Assert.IsType<AttributeUsageAttribute>(usage);
        Assert.Equal(AttributeTargets.Class | AttributeTargets.Struct, ((AttributeUsageAttribute)usage).ValidOn);
        Assert.True(typeof(EntityAttribute).IsSealed);
    }

    [Fact]
    public void Test_ParameterAttribute_Usage()
    {
        var usage = Assert.Single(typeof(ParameterAttribute).GetCustomAttributes(typeof(AttributeUsageAttribute), false));

        Assert.Equal(AttributeTargets.Property, ((AttributeUsageAttribute)usage).ValidOn);
        Assert.True(typeof(ParameterAttribute).IsSealed);
    }

    [Fact]
    public void Test_ParameterAttribute_Type()
    {
        var attribute = new ParameterAttribute(DbType.AnsiString);

        Assert.Equal(DbType.AnsiString, attribute.Type);
        Assert.Null(attribute.Size);
    }

    [Fact]
    public void Test_ParameterAttribute_Type_Size()
    {
        var attribute = new ParameterAttribute(DbType.String, 42);

        Assert.Equal(DbType.String, attribute.Type);
        Assert.Equal(42, attribute.Size);
    }

    [Fact]
    public void Test_CommandExtensions_AddParameter()
    {
        var mockCommand = new Mock<IDbCommand>();
        var mockParameterCollection = new Mock<IDataParameterCollection>();
        var mockParameter1 = new Mock<IDbDataParameter>();
        var mockParameter2 = new Mock<IDbDataParameter>();
        var mockParameter3 = new Mock<IDbDataParameter>();

        mockCommand.SetupSequence(c => c.CreateParameter())
            .Returns(mockParameter1.Object)
            .Returns(mockParameter2.Object)
            .Returns(mockParameter3.Object);

        mockCommand.SetupGet(c => c.Parameters).Returns(mockParameterCollection.Object);

        var command = mockCommand.Object;

        var result1 = command.AddParameter("param1", DbType.String, 10, "value1");
        var result2 = command.AddParameter("param2", DbType.AnsiString, "value2");
        var result3 = command.AddParameter("param3", DbType.String, "value3");

        Assert.Same(command, result1);
        Assert.Same(command, result2);
        Assert.Same(command, result3);

        mockParameterCollection.Verify(pc => pc.Add(It.IsAny<IDbDataParameter>()), Times.Exactly(3));
        mockParameterCollection.Verify(pc => pc.Add(mockParameter1.Object), Times.Once);
        mockParameterCollection.Verify(pc => pc.Add(mockParameter2.Object), Times.Once);
        mockParameterCollection.Verify(pc => pc.Add(mockParameter3.Object), Times.Once);

        mockParameter1.VerifySet(p => p.ParameterName = "param1", Times.Once);
        mockParameter1.VerifySet(p => p.DbType = DbType.String, Times.Once);
        mockParameter1.VerifySet(p => p.Value = "value1", Times.Once);
        mockParameter1.VerifySet(p => p.Size = 10, Times.Once);

        mockParameter2.VerifySet(p => p.ParameterName = "param2", Times.Once);
        mockParameter2.VerifySet(p => p.DbType = DbType.AnsiString, Times.Once);
        mockParameter2.VerifySet(p => p.Value = "value2", Times.Once);
        mockParameter2.VerifySet(p => p.Size = 8000, Times.Once);

        mockParameter3.VerifySet(p => p.ParameterName = "param3", Times.Once);
        mockParameter3.VerifySet(p => p.DbType = DbType.String, Times.Once);
        mockParameter3.VerifySet(p => p.Value = "value3", Times.Once);
        mockParameter3.VerifySet(p => p.Size = 4000, Times.Once);
    }
}