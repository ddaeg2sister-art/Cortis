using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace Cortis
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            LoadTodayStudyStatus();
        }


        // 홈 화면이 다시 나타날 때마다
        // 저장된 학습 기록을 다시 불러옴
        protected override void OnAppearing()
        {
            base.OnAppearing();

            LoadTodayStudyStatus();
        }


        // ==========================================
        // 오늘의 학습 현황 불러오기
        // ========================================== 
        private void LoadTodayStudyStatus()
        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");


            // 날짜 표시
            DateLabel.Text =
                DateTime.Today.ToString(
                    "yyyy년 M월 d일");


            // PracticePage에서 저장한 기록 불러오기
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


            // ======================================
            // 오늘 통계 표시
            // ======================================

            SessionCountLabel.Text =
                sessions.ToString();


            SolvedCountLabel.Text =
                solved.ToString();


            WrongCountLabel.Text =
                wrong.ToString();


            // ======================================
            // 오늘 목표 진행도
            // ======================================

            int progressSolved =
                Math.Min(solved, 3);


            ProgressTextLabel.Text =
                $"{progressSolved} / 3 문제";


            TodayProgressBar.Progress =
                Math.Min(
                    solved / 3.0,
                    1.0);


            // ======================================
            // 학습 상태 표시
            // ======================================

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


        // ==========================================
        // 실습 시작
        // ==========================================
        private async void OnStartPracticeClicked(
            object sender,
            EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PracticePage));
        }
    }
}