public class AddCoinFeedback : Feedback
{
    public override void PlayFeedback()
    {
        GameManager.Instance.coinPoint.Value++;
    }

    public override void StopFeedback()
    {
        
    }
}
