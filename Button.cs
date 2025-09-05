namespace MP_KT8_2025;

public class Button
{
    public string Text { get; set; }

    private readonly Lock _objectLock = new();
    private EventHandler? _onClick;

    private const int OnClickMaxSubscribers = 3;
    private int _onClickSubscribersCounter;

    public Button(string text)
    {
        Text = text;
    }

    public event EventHandler? OnClick
    {
        add
        {
            if (_onClickSubscribersCounter >= OnClickMaxSubscribers)
            {
                throw new Exception($"Max count of {OnClickMaxSubscribers} reached");
            }

            lock (_objectLock)
            {
                _onClick += value;
                _onClickSubscribersCounter += 1;
            }
        }
        remove
        {
            lock (_objectLock)
            {
                _onClick -= value;
                _onClickSubscribersCounter -= 1;
            }
        }
    }

    private void InvokeOnClick()
    {
        lock (_objectLock)
        {
            _onClick?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Click()
    {
        InvokeOnClick();
    }
}
