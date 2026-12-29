using Avalonia.Controls;

namespace SubTrack.Views;

public partial class SubscriptionFormView : UserControl
{
    public SubscriptionFormView()
    {
        InitializeComponent();

        // Form açılınca imleç doğrudan ad alanına gelsin.
        Loaded += (_, _) => NameBox.Focus();
    }
}
