using System.Threading;

void PrintWithDelay(string[] lines, int delay)
{
    foreach (string line in lines)
    {
		if (string.IsNullOrWhiteSpace(line)) 
		{
			Console.Write(line);
		}
		else 
		{
	   		foreach (char c in line)
			{
				Console.Write(c);
				Thread.Sleep(delay);
	   		}
	   		Console.WriteLine();
		}
    }
}

string[] ascii = [
	@"   $$$$$\                                                          $$$$$$\  $$$$$$$$\ ",
	@"   \__$$ |                                                        $$  __$$\ \____$$  |",
	@"      $$ | $$$$$$\   $$$$$$\   $$$$$$$\ $$\   $$\  $$$$$$\        $$ /  \__|    $$  / ",
	@"      $$ |$$  __$$\ $$  __$$\ $$  _____|$$ |  $$ | \____$$\       $$$$$$$\     $$  /  ",
	@"$$\   $$ |$$ /  $$ |$$ /  $$ |\$$$$$$\  $$ |  $$ | $$$$$$$ |      $$  __$$\   $$  /   ",
	@"$$ |  $$ |$$ |  $$ |$$ |  $$ | \____$$\ $$ |  $$ |$$  __$$ |      $$ /  $$ | $$  /    ",
	@"\$$$$$$  |\$$$$$$  |\$$$$$$  |$$$$$$$  |\$$$$$$  |\$$$$$$$ |       $$$$$$  |$$  /     ",
	@" \______/  \______/  \______/ \_______/  \______/  \_______|       \______/ \__/      "
];

PrintWithDelay(ascii, 0);
