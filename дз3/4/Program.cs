static void ShowMessage()
{
    Console.WriteLine("Время вышло!");
}
GameTimer timer = new GameTimer(3);

timer.TimeUp += ShowMessage;

timer.Tick();
timer.Tick();
timer.Tick();