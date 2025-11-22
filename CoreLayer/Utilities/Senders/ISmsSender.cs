using mpNuget;

namespace CoreLayer.Utilities.Senders
{
	public interface ISmsSender
	{
		void SendSms(string Text, string To, SmsType Type);
	}

	public class SmsSender : ISmsSender
	{
		private const string UserName = "9334062314";
		private const string Password = "G0@M1";
		private const string From = "10007295560724";
		private const string From2 = "500027100100000";

		public void SendSms(string Text, string To, SmsType Type)
		{
			try
			{
				RestClient RestClient = new RestClient(UserName, Password);

				int BodyId = 0;

				switch (Type)
				{
					case SmsType.RegisterLogin:
						BodyId = 222330;
						break;
					case SmsType.Login:
						BodyId = 222330;
						break;

					case SmsType.SubmitOrder:
						BodyId = 222330;
						break;
					case SmsType.OrderPreparation:
						BodyId = 222331;
						break;
					case SmsType.OrderSent:
						BodyId = 222332;
						break;
					case SmsType.ForgotPassword:
						BodyId = 223893;
						break;
					case SmsType.OrderPaid:
						BodyId = 223898;
						break;
					case SmsType.ConfirmedOrderFromUnAuthorizedUser:
						BodyId = 223918;
						break;
				}

				RestClient.SendByBaseNumber(Text, To, BodyId);
			}
			catch { }
		}
	}
	public enum SmsType
	{
		SubmitOrder,
		OrderPreparation,
		OrderSent,
		OrderPaid,
		ConfirmedOrderFromUnAuthorizedUser,
		ForgotPassword,
		RegisterLogin,
		Login,
	}
}
