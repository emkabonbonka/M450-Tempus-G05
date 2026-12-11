using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.UnitTests;

[TestClass]
public class LohnTests
{
    private static LohnEingabe Eingabe(string modell = "Stundenlohn", decimal ansatz = 30m, decimal korrektur = 0m, decimal zulagen = 0m, decimal abzuege = 0m)
        => new("Testfirma", modell, ansatz, korrektur, zulagen, abzuege, 0m, 0m, 0m, 0m, "", false);

    [TestMethod]
    public void TF15_Abnahmebeispiel()
    {
        // Arrange
        var eingabe = Eingabe(zulagen: 20m, abzuege: 35m);
        int minuten = 450 + 30;
        // Act
        var ist = Lohn.Berechne(eingabe, minuten);
        // Assert
        Assert.AreEqual(240m, ist.Basis);
        Assert.AreEqual(260m, ist.Brutto);
        Assert.AreEqual(35m, ist.Abzuege);
        Assert.AreEqual(225m, ist.Netto);
    }
    [TestMethod]
    public void Stundenlohn_KaufmaennischeRundung()
    {
        // Arrange
        var eingabe = Eingabe(ansatz: 30.30m);
        // Act
        var ist = Lohn.Berechne(eingabe, 1);
        // Assert
        Assert.AreEqual(0.51m, ist.Basis);
    }
    [TestMethod]
    public void Monatslohn_Korrektur()
    {
        // Arrange
        var eingabe = Eingabe("Monatslohn", 3000m, -100m, 50m, 200m);
        // Act
        var ist = Lohn.Berechne(eingabe, 0);
        // Assert
        Assert.AreEqual(3000m, ist.Basis);
        Assert.AreEqual(2750m, ist.Netto);
    }
    [TestMethod]
    public void NegativerAnsatz()
    {
        // Arrange
        var eingabe = Eingabe(ansatz: -1m);
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    public void ZuVieleDezimalstellen()
    {
        // Arrange
        var eingabe = Eingabe(ansatz: 30.001m);
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    public void BetragUeberMaximum()
    {
        // Arrange
        var eingabe = Eingabe(ansatz: 1000000.01m);
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    public void AbzuegeUeberBrutto()
    {
        // Arrange
        var eingabe = Eingabe(abzuege: 100m);
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    public void UnbekanntesModell()
    {
        // Arrange
        var eingabe = Eingabe("Unbekannt");
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    public void NegativerBruttolohn()
    {
        // Arrange
        var eingabe = Eingabe(korrektur: -100m);
        // Act
        Exception? fehler = null;
        try { Lohn.Berechne(eingabe, 60); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }

}
