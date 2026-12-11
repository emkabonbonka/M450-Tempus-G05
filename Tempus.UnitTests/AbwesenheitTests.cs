using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.UnitTests;

[TestClass]
public class AbwesenheitTests
{
    [TestMethod]
    [DataRow("Ferien", 480, 480, 0)]
    [DataRow("Krankheit", 480, 480, 0)]
    [DataRow("Unbezahlter Urlaub", 0, 0, 0)]
    [DataRow("Sabbatical", 0, 0, 0)]
    [DataRow("Gleitzeitabbau", 480, 0, -480)]
    public void TF11_TF12_TF13_Abwesenheit_Tagesbilanz(string art, int soll, int gutschrift, int differenz)
    {
        // Arrange
        int plan = 480, arbeit = 0;
        // Act
        var ist = Arbeitszeit.Berechne(plan, arbeit, art);
        // Assert
        Assert.AreEqual(plan, ist.Plan);
        Assert.AreEqual(soll, ist.Soll);
        Assert.AreEqual(gutschrift, ist.Gutschrift);
        Assert.AreEqual(differenz, ist.Differenz);
    }

}
