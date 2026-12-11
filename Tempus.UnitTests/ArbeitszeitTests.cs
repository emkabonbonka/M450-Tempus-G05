using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.UnitTests;

[TestClass]
public class ArbeitszeitTests
{
    [TestMethod]
    public void TF01_Netto_Normalfall()
    {
        // Arrange
        int von = 480, bis = 750, pause = 30;
        // Act
        int ist = Arbeitszeit.Netto(von, bis, pause);
        // Assert
        Assert.AreEqual(240, ist);
    }
    [TestMethod]
    [DataRow(480, 481, 0, 1)]
    [DataRow(480, 540, 0, 60)]
    [DataRow(1380, 1440, 0, 60)]
    public void Netto_Grenzwerte(int von, int bis, int pause, int netto)
    {
        // Arrange
        int erwartung = netto;
        // Act
        int ist = Arbeitszeit.Netto(von, bis, pause);
        // Assert
        Assert.AreEqual(erwartung, ist);
    }
    [TestMethod]
    [DataRow(480, 540, -1)]
    [DataRow(480, 540, 60)]
    [DataRow(480, 540, 61)]
    [DataRow(540, 480, 0)]
    [DataRow(480, 480, 0)]
    [DataRow(-1, 60, 0)]
    [DataRow(1380, 1441, 0)]
    public void TF23_TF24_TF25_UngueltigeBuchung(int von, int bis, int pause)
    {
        // Arrange
        int beginn = von;
        // Act
        Exception? fehler = null;
        try { Arbeitszeit.Netto(beginn, bis, pause); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    [DataRow("00:00", false, 0)]
    [DataRow("23:59", false, 1439)]
    [DataRow("24:00", true, 1440)]
    public void Minute_GueltigeZeit(string zeit, bool tagesende, int soll)
    {
        // Arrange
        string eingabe = zeit;
        // Act
        int ist = Arbeitszeit.Minute(eingabe, tagesende);
        // Assert
        Assert.AreEqual(soll, ist);
    }
    [TestMethod]
    [DataRow("24:00")]
    [DataRow("12:60")]
    [DataRow("25:00")]
    [DataRow("abc")]
    public void Minute_UngueltigeZeit(string zeit)
    {
        // Arrange
        string eingabe = zeit;
        // Act
        Exception? fehler = null;
        try { Arbeitszeit.Minute(eingabe); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }
    [TestMethod]
    [DataRow("2000-01-01", 2000)]
    [DataRow("2099-12-31", 2099)]
    public void Datum_Grenzwerte(string text, int jahr)
    {
        // Arrange
        string eingabe = text;
        // Act
        DateOnly ist = Arbeitszeit.Datum(eingabe);
        // Assert
        Assert.AreEqual(jahr, ist.Year);
    }
    [TestMethod]
    [DataRow("1999-12-31")]
    [DataRow("2100-01-01")]
    [DataRow("2026-02-30")]
    public void TF26_Datum_Ungueltig(string text)
    {
        // Arrange
        string eingabe = text;
        // Act
        Exception? fehler = null;
        try { Arbeitszeit.Datum(eingabe); } catch (Exception ex) { fehler = ex; }
        // Assert
        Assert.IsTrue(fehler is Fachfehler, "Fachfehler erwartet.");
    }

}
