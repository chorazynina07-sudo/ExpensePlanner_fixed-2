namespace ExpensePlanner.Services
{
    public static class EmailTemplates
    {
        public static string ConfirmEmail(string link)
        {
            return $"<p>Potwierdź swoje konto klikając link: <a href=\"{link}\">Potwierdź e-mail</a></p>";
        }

        public static string ForgotPassword(string link)
        {
            return $"<p>Aby zresetować hasło kliknij: <a href=\"{link}\">Reset hasła</a></p>";
        }
    }
}
