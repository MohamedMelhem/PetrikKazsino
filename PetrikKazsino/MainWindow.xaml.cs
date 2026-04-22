using System;
using System.Windows;
using System.Windows.Media;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PetrikKazsino
{
	public partial class MainWindow : Window
	{
		Random rnd = new Random();
		int credit = 100;
		MediaPlayer player = new MediaPlayer();

		public MainWindow()
		{
			InitializeComponent();
		}

		private async void Button_Click(object sender, RoutedEventArgs e)
		{
			WorL.Content = "";
			string[] emojik =
			{
				"💎","🍒","🍋","🔔","⭐","7️⃣","🍀","👑","🎰","💰"
			};

			int delay = 50;

			if (credit <= 9)
			{
				WorL.Content = "nincs kredited";
				WorL.Foreground = Brushes.OrangeRed;
				return;
			}

			credit -= 10;
			player.Open(new Uri("machine.mp3", UriKind.Relative));
			player.Play();
			int[] slots = new int[9];

			// 🎰 SPIN ANIMÁCIÓ
			for (int i = 0; i < 20; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					slots[j] = rnd.Next(emojik.Length);
				}

				slot12.Content = emojik[slots[0]];
				slot22.Content = emojik[slots[1]];
				slot32.Content = emojik[slots[2]];

				slot4.Content = emojik[slots[3]];
				slot5.Content = emojik[slots[4]];
				slot6.Content = emojik[slots[5]];

				slot7.Content = emojik[slots[6]];
				slot8.Content = emojik[slots[7]];
				slot9.Content = emojik[slots[8]];

				await Task.Delay(delay);
				delay += 10;
			}

			// 🎯 VÉGSŐ ÁLLÁS
			for (int j = 0; j < 9; j++)
			{
				slots[j] = rnd.Next(emojik.Length);
			}

			string s0 = emojik[slots[0]];
			string s1 = emojik[slots[1]];
			string s2 = emojik[slots[2]];
			string s3 = emojik[slots[3]];
			string s4 = emojik[slots[4]];
			string s5 = emojik[slots[5]];
			string s6 = emojik[slots[6]];
			string s7 = emojik[slots[7]];
			string s8 = emojik[slots[8]];

			slot12.Content = s0;
			slot22.Content = s1;
			slot32.Content = s2;

			slot4.Content = s3;
			slot5.Content = s4;
			slot6.Content = s5;

			slot7.Content = s6;
			slot8.Content = s7;
			slot9.Content = s8;
			bool win =
			(
				(s0 == s1 && s1 == s2) ||
				(s3 == s4 && s4 == s5) ||
				(s6 == s7 && s7 == s8) ||

				(s0 == s3 && s3 == s6) ||
				(s1 == s4 && s4 == s7) ||
				(s2 == s5 && s5 == s8) ||

				(s0 == s4 && s4 == s8) ||
				(s2 == s4 && s4 == s6)
			);


			if (win)
			{
				credit += 50;

				WorL.Content = "🎉 WIN 🎉";
				WorL.Foreground = Brushes.LimeGreen;

				eredmenyBox.Items.Add($"🎉 WIN | Credit: {credit}");

				player.Open(new Uri("slot.mp3", UriKind.Relative));
				player.Play();
			}
			else
			{
				WorL.Content = "💀 LOSE";
				WorL.Foreground = Brushes.Red;

				eredmenyBox.Items.Add($"💀 LOSE | Credit: {credit}");
			}

			WorL.FontSize = 40;
			WorL.FontWeight = FontWeights.Bold;

			kreditszam.Content = $"Credit: {credit}";
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			credit += 150;
			kreditszam.Content = $"Credit: {credit}";
			eredmenyBox.Items.Add("💰 +150 Credit");
			player.Open(new Uri("penz.mp3", UriKind.Relative));
			player.Play();
		}
	}
}