using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class InscriptionPage : ContentPage
{
    public InscriptionPage()
        : this(new InscriptionPageVueModeles())
    {
    }

    public InscriptionPage(InscriptionPageVueModeles vuesModeles)
	{
		InitializeComponent();
        BindingContext = vuesModeles;   // relie la Vue au VueModèle
    }
}