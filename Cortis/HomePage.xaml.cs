using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace Cortis
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();

            LoadTodayStudyStatus();
        }

        

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // 마이 페이지나 실습 페이지에서
            // 홈으로 돌아올 때마다 다시 읽음
            LoadTodayStudyStatus();
        }


        private async void LoadTodayStudyStatus()
        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");

            int sessions =
                Preferences.Default.Get(
                    $"Session_{today}",
                    0);

            int solved =
                Preferences.Default.Get(
                    $"Solved_{today}",
                    0);

            int wrong =
                Preferences.Default.Get(
                    $"Wrong_{today}",
                    0);


            // ★ 저장값 확인용
            await DisplayAlert(
                "홈에서 읽은 값",
                $"날짜: {today}\n" +
                $"실습: {sessions}\n" +
                $"해결: {solved}\n" +
                $"오답: {wrong}",
                "확인");


            DateLabel.Text =
                DateTime.Today.ToString(
                    "yyyy년 M월 d일");


            SessionCountLabel.Text =
                sessions.ToString();

            SolvedCountLabel.Text =
                solved.ToString();

            WrongCountLabel.Text =
                wrong.ToString();


            int progressSolved =
                Math.Min(solved, 3);

            ProgressTextLabel.Text =
                $"{progressSolved} / 3 문제";

            TodayProgressBar.Progress =
                Math.Min(
                    solved / 3.0,
                    1.0);


            if (solved >= 3)
            {
                StatusLabel.Text =
                    "학습 완료";

                StatusLabel.TextColor =
                    Color.FromArgb("#15803D");

                StatusBorder.BackgroundColor =
                    Color.FromArgb("#DCFCE7");
            }
            else if (solved > 0)
            {
                StatusLabel.Text =
                    "학습 중";

                StatusLabel.TextColor =
                    Color.FromArgb("#D97706");

                StatusBorder.BackgroundColor =
                    Color.FromArgb("#FEF3C7");
            }
            else
            {
                StatusLabel.Text =
                    "학습 전";

                StatusLabel.TextColor =
                    Color.FromArgb("#2563EB");

                StatusBorder.BackgroundColor =
                    Color.FromArgb("#EEF2FF");
            }
        }


        private async void OnStartPracticeClicked(
            object sender,
            EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PracticePage));
        }
    }
}