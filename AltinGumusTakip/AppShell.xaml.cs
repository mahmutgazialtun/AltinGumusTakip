using AltinGumusTakip.Helpers;
using AltinGumusTakip.Views;

namespace AltinGumusTakip;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Rotalar.AlimGecmisi, typeof(AlimGecmisiSayfasi));
        Routing.RegisterRoute(Rotalar.AlimEkle, typeof(AlimEkleSayfasi));
    }
}