/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 4xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Popes
 *--------------------------------------------------------------
 */

namespace Popes;

public class Pope
{
    public int From { get; set; }
    public int? To { get; set; }
    public bool IsHoly { get; set; }
    public bool IsBlessed { get; set; }
    public string Name { get; set; }
    public string NameCount { get; set; }
    public string AdditionalName { get; set; }
}