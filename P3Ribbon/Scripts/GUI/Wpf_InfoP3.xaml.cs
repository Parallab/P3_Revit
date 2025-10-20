using System;
using System.Text;
using System.Windows;
using System.IO;
using System.Reflection;
using Microsoft.Web.WebView2.Core;
using P3Ribbon;
using static Autodesk.Internal.Windows.SwfMediaPlayer;
using System.Windows.Forms;

namespace P3Ribbon.Scripts.GUI
{
	/// <summary>
	/// Logica di interazione per UserControl1.xaml
	/// </summary>
	public partial class Wpf_InfoP3 : Window, IDisposable
	{
		public Wpf_InfoP3()
		{
			InitializeComponent();
			Loaded += Wpf_InfoP3_Loaded;
			//LoadMap();
			//var htmlPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "map.html");
			//webView.Source = new Uri(htmlPath);
			//LoadMap2();
			//InitializeWebView2();
			//InitializeWebView();
			//ShowOnlyDivByClassAsync("flex_cell av_three_fourth p3-body");
		}
		//private void LoadMap2()
		//{
		//	string htmlPath = Supporto.TrovaPercorsoRisorsaInstaller("map.html");
		//	webView.Source = new Uri(htmlPath);
		//}

		//	private async Task ShowOnlyDivByClassAsync(string divClass)
		//	{
		//		string classSelector = "." + divClass.Replace(' ', '.');

		//		string script = $@"
		//	var target = document.querySelector('{classSelector}');
		//	if(target) {{
		//		Array.from(document.body.children).forEach(el => {{
		//			if(el !== target) el.style.display = 'none';
		//		}});
		//		target.style.display = 'block';
		//	}} else {{
		//		console.log('Div not found: {classSelector}');
		//	}}
		//";

		//		await webView.ExecuteScriptAsync(script);
		//	}

		//	private async void InitializeWebView()
		//	{
		//		// Create a custom WebView2 environment under your DLL folder
		//		string dllDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		//		string userDataFolder = Path.Combine(dllDir, "WebView2Data");
		//		Directory.CreateDirectory(userDataFolder);

		//		var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
		//		await webView.EnsureCoreWebView2Async(env);

		//		// Now navigate
		//		webView.Source = new Uri("https://p3italy.it/");
		//	}

		private async void Wpf_InfoP3_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				if (webView == null)
					return;
				if (webView.CoreWebView2 != null)
					return;

				// Use a writable folder for WebView2 data (not under Program Files)
				string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				string userDataFolder = Path.Combine(localAppData, "P3Ribbon", "WebView2Data");
				Directory.CreateDirectory(userDataFolder);

				var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
				await webView.EnsureCoreWebView2Async(env);

				// Path to your local HTML file
				string htmlPath = Supporto.TrovaPercorsoRisorsaInstaller("map.html");

				// Navigate to local file or fallback URL
				if (File.Exists(htmlPath))
					webView.Source = new Uri(htmlPath);
				else
					webView.Source = new Uri("https://p3italy.it/");
			}
			catch (Exception ex)
			{
				//MessageBox.Show($"WebView2 initialization failed:\n{ex.Message}", "Error");
			}
		}

		private async void InitializeWebView2()
		{
			//Puts WebView2’s cache/profile data in:
			//C:\Users\<you>\AppData\Local\P3Ribbon\WebView2Data
			//which is writable by your user.
			//Bypasses Revit’s locked install directory.
			//Works both in debugging and inside Revit’s environment.

			//WebView2, by default, uses the current executable’s folder for its profile (in this case, Revit.exe).
			//Revit is installed under C:\Program Files, which is protected by UAC.
			//When WebView2 tries to write there, you get the “non è in grado di leggere e scrivere” message.
						try
			{
				// Prevent double initialization
				if (webView.CoreWebView2 != null)
					return;

				// Use a safe user data folder (outside Program Files)
				string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				string userDataFolder = Path.Combine(localAppData, "P3Ribbon", "WebView2Data");
				Directory.CreateDirectory(userDataFolder);

				// Create the WebView2 environment
				var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
				await webView.EnsureCoreWebView2Async(env);

				// Then navigate to your local file
				//string dllFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
				//string htmlPath = Path.Combine(dllFolder, "Resources", "map.html");
				string htmlPath = Supporto.TrovaPercorsoRisorsaInstaller("map.html");
				webView.Source = new Uri(htmlPath);
			}
			catch (Exception ex)
			{
				//MessageBox.Show("WebView2 init failed: " + ex.Message);
			}
		}
		//	private async void LoadMap()
		//	{
		//		await webView.EnsureCoreWebView2Async(null);

		//		//			string html = @"<!DOCTYPE html>
		//		//<html>
		//		//<body style='margin:0;padding:0;overflow:hidden'>
		//		//<iframe 
		//		//	width='100%' 
		//		//	height='100%' 
		//		//	style='border:0' 
		//		//	loading='lazy' 
		//		//	referrerpolicy='no-referrer-when-downgrade'
		//		//	src='https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d2871.706471854775!2d11.7720038!3d45.4627018!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x477ed718eafe32e1:0x6b2acaf9f8ad15bc!2sP3+srl!5e0!3m2!1sit!2sit!4v1697567890123!5m2!1sit!2sit'>
		//		//</iframe>
		//		//</body>
		//		//</html>";
		//		//			// Encode HTML into a data URL
		//		//			string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(html));
		//		//			string dataUrl = "data:text/html;base64," + base64;

		//		//			webView.Source = new Uri(dataUrl);
		//		//			//webView.NavigateToString(html);

		//		var htmlPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "map.html");
		//		webView.Source = new Uri(htmlPath);
		//	}

		public void Dispose()
		{

		}
	}
}
