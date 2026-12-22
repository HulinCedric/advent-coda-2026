using System.Globalization;

namespace Day22.Tests;

public class Rename_me_Should
{
    // La valeur est amplifiée selon un schéma propre à l’`Upside Down` : (×3 puis +1)
    [Fact]
    public void Amplification_neuronale()
    {
        var opérationMentale = "@ 4";

        //@ 4 → 13
        // 
        // 4 x 3 + 1 → 13 

        var resultat = Calculate(opérationMentale);

        resultat.Should().Be(13);
    }

    private static int Calculate(string opérationMentale)
    {
        var value = int.Parse(opérationMentale[2..], NumberStyles.Integer, CultureInfo.InvariantCulture);

        return 3 * value + 1;
    }
}