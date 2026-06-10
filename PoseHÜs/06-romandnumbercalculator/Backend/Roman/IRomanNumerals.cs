/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung
*--------------------------------------------------------------
* Description: RomanNumerals
*--------------------------------------------------------------
*/

namespace RomanNumberServer.Roman;

public interface IRomanNumerals
{
    string ConvertToRomanLiteral(int number);

    int ConvertFromRomanLiteral(string roman);
}