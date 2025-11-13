namespace Hotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{

	App PropriedadesApp;

	public ContratacaoHospedagem()
	{
		InitializeComponent();

		PropriedadesApp = (App)Application.Current;

		pckQuarto.ItemsSource = PropriedadesApp.lista_quartos;

		dtpCheckin.MinimumDate = DateTime.Now;
		dtpCheckin.MaximumDate = DateTime.Now.AddMonths(1);
        dtpCheckin.Date = DateTime.Today;

		dtpCheckout.MinimumDate = dtpCheckin.Date.AddDays(1);
		dtpCheckout.MaximumDate = dtpCheckin.Date.AddMonths(6);
		dtpCheckout.Date = dtpCheckin.Date.AddDays(1);


    }

    private void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			Navigation.PushAsync(new HospedagemContratada());
        }
		catch (Exception ex)
		{
			DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void dtpCheckin_DateSelected(object sender, DateChangedEventArgs e)
    {
		DatePicker elemento = sender as DatePicker;

		DateTime data_selecionada_checkin = elemento.Date;

		dtpCheckout.MinimumDate = data_selecionada_checkin.AddDays(1);
		dtpCheckout.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }
}