// 씬을 다시 불러온 뒤 시작 화면 없이 바로 시작할지 (세부 기획서 009 Q4).
// 게임 오버 창의 [마지막 새벽부터]·[처음부터]가 정하고, 다시 불러온 씬의 TitleScreen이 한 번 읽고 지운다.
// 씬을 넘어 살아남아야 해서 static으로 둔다.
public enum StartMode
{
    ShowTitle,
    NewGame,
    Continue
}

public static class StartRequest
{
    public static StartMode Pending { get; set; } = StartMode.ShowTitle;

    public static StartMode Take()
    {
        StartMode mode = Pending;
        Pending = StartMode.ShowTitle;
        return mode;
    }
}
