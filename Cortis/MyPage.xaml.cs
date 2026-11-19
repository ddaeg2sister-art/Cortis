using System;

namespace Cortis
{
    public partial class MyPage : ContentPage
    {
        public MyPage()
        {
            InitializeComponent();

            LoadStudyHistory();
        }


        protected override void OnAppearing()
        {
            base.OnAppearing();

            LoadStudyHistory();
        }


        private void LoadStudyHistory()
        {
            HistoryLayout.Children.Clear();


            int totalSessions = 0;
            int totalSolved = 0;
            int totalWrong = 0;


            // 최근 7일 기록 표시
            for (int i = 0; i < 7; i++)
            {
                DateTime date =
                    DateTime.Today.AddDays(-i);


                string keyDate =
                    date.ToString("yyyy-MM-dd");


                int sessions =
                    Preferences.Default.Get(
                        $"Session_{keyDate}",
                        0);


                int solved =
                    Preferences.Default.Get(
                        $"Solved_{keyDate}",
                        0);


                int wrong =
                    Preferences.Default.Get(
                        $"Wrong_{keyDate}",
                        0);


                totalSessions += sessions;
                totalSolved += solved;
                totalWrong += wrong;


                string studyText;

                if (solved == 0)
                {
                    studyText = "학습 없음";
                }
                else
                {
                    studyText =
                        $"{solved}문제 해결 · 오답 {wrong}회";
                }


                var dateLabel =
                    new Label
                    {
                        Text =
                            date.ToString(
                                "M월 d일"),

                        FontSize = 16,

                        FontAttributes =
                            FontAttributes.Bold,

                        TextColor =
                            Color.FromArgb("#172033")
                    };


                var resultLabel =
                    new Label
                    {
                        Text = studyText,

                        FontSize = 14,

                        TextColor =
                            Color.FromArgb("#64748B")
                    };


                var layout =
                    new VerticalStackLayout
                    {
                        Spacing = 4
                    };


                layout.Children.Add(
                    dateLabel);

                layout.Children.Add(
                    resultLabel);


                var border =
                    new Border
                    {
                        BackgroundColor =
                            Color.FromArgb("#F8FAFC"),

                        Stroke =
                            Color.FromArgb("#E2E8F0"),

                        StrokeThickness = 1,

                        Padding =
                            new Thickness(14),

                        Content =
                            layout
                    };


                HistoryLayout.Children.Add(
                    border);
            }


            TotalSessionLabel.Text =
                totalSessions.ToString();


            TotalSolvedLabel.Text =
                totalSolved.ToString();


            TotalWrongLabel.Text =
                totalWrong.ToString();
        }
    }
}