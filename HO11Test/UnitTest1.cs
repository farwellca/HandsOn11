namespace HO11Test;

using FluentAssertions;
using Moq;
using AutoFixture;
using HO11;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics.CodeAnalysis;

public class UnitTest1
{
    [Fact]
    public void f1_3_should_be_4()
    {
        A.f1(3).Should().Be(4);
    }

    [Fact]
    public void f1_neg1_should_be_0()
    {
        A.f1(-1).Should().Be(0);
    }

    [Fact]
    public void f1_neg3_should_be_neg2()
    {
        A.f1(-3).Should().Be(-2);
    }

    [Fact]
    public void f1_should_be_plus1()
    {

        Fixture fixture = new Fixture();
        int initial = fixture.Create<int>();
        int expected = initial + 1;

        A.f1(initial).Should().Be(expected);
    }

    [Fact]
    public void f2_should_be_plus2()
    {

        Fixture fixture = new Fixture();
        int initial = fixture.Create<int>();
        int expected = initial + 2;

        A.f2(initial).Should().Be(expected);
    }

    [Fact]
    public void f5_should_be_first_divided_by_second()
    {
        Fixture fixture = new Fixture();
        int first = fixture.Create<int>();
        int second = fixture.Create<int>();
        double expected = first/second;

        A.f5(first,second).Should().Be(expected);

    }

    [Fact]
    public void f6_5_should_be_10()
    {

        A.f6(5).Should().Be(10);
    }

    [Fact]
    public void f6_positive_should_add_5()
    {
        Fixture fixture = new Fixture();
        int initial = fixture.Create<int>();
        int expected = initial + 5;

        A.f6(initial).Should().Be(expected);
    }

    [Fact]
    public void f6_negative_should_throw_exception()
    {
        Fixture fixture = new Fixture();
        int initial = -1 * fixture.Create<int>();

        Action act = () => A.f6(initial);

        act.Should().Throw<Exception>().WithMessage("x can't be negative");
    }

    [Fact]
    public void f7_should_add_more_stuff()
    {
        Fixture fixture = new Fixture();
        string initial = fixture.Create<string>();

        string expected = initial + " more stuff";

        A.f7(initial).Should().Be(expected);
    }

    [Fact]
    public void g1_should_add_8()
    {
        Fixture fixture = new Fixture();
        int initial = fixture.Create<int>();
        int expected = initial + 8;
        
        var a = new Mock<IA>();

        a.Setup(x => x.f8(It.IsAny<int>())).Returns(expected);

        var b = B.g1(initial, a.Object);

        b.Should().Be(expected);
    }
}
