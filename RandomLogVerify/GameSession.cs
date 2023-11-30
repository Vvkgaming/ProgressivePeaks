
using System.Collections.Generic;
/*
 * Vivek Sharma
 * Game Developer
 * Dec 2022
 */
/*
 * A Session Can be like Respin Session or Free spin session or Tumble Session
 * Define Full Session properties here
 */
public class GameSession {

	public string Id;
	public double totalWin;
	public List<Round> rounds;

}

/*
 * A round can be a base Spin or Single free spin or respin or a tumble
 * Define Round parameter here
 */
public struct Round
{
	public List<int> stopPositions;
	public int reelSet;
	public double win;
	public int mysteryId;
}
