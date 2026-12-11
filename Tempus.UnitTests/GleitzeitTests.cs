using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.UnitTests;

[TestClass]
public class GleitzeitTests
{
    [TestMethod]
    public void TF10_Teilzeit_Tagesdifferenz()
    {
        // Arrange
        int plan = 288, arbeit = 360;
        // Act
        var ist = Arbeitszeit.Berechne(plan, arbeit, null);
        // Assert
        Assert.AreEqual(288, ist.Soll);
        Assert.AreEqual(72, ist.Differenz);
    }
    [TestMethod]
    [DataRow(480, 480, 0)]
    [DataRow(480, 420, -60)]
    [DataRow(480, 0, -480)]
    [DataRow(0, 120, 120)]
    public void Tagesbilanz_NormalUndGrenzfaelle(int plan, int arbeit, int differenz)
    {
        // Arrange
        int soll = differenz;
        // Act
        var ist = Arbeitszeit.Berechne(plan, arbeit, null);
        // Assert
        Assert.AreEqual(plan, ist.Soll);
        Assert.AreEqual(soll, ist.Differenz);
    }

}
