using CoreLayer.ViewModels.Account;
using CoreLayer.ViewModels.Account.Address;
using System.Collections.Generic;

namespace CoreLayer.Mappers.Users
{
	public class UserMapper
	{
		#region (User Map To Edit User View Model)
		public static EditUserViewModel UserMapToEditUserViewModel(DataLayer.Entities.Users.User User)
		{
			return new EditUserViewModel()
			{
				Id = User.Id,
				UserName = User.UserName,
				Name = User.Name,
				Family = User.Family,
				Mobile = User.Mobile,
				Password = User.Password,
				Email = User.Email,
				Type = User.Type,
			};
		}
		#endregion

		#region (User Map To Account Information)
		public static AccountInformationViewModel UserMapToAccountInformation(DataLayer.Entities.Users.User User)
		{
			return new AccountInformationViewModel()
			{
				Email = User.Email,
				Family = User.Family,
				Mobile = User.Mobile,
				Name = User.Name,
				Password = User.Password,
				UserName = User.UserName,
			};
		}
		#endregion

		#region (User Addresses Map To User Addresses For Show View Model)
		public static List<UserAddressesForShowViewModel> UserAddressesMapToUserAddressesForShowViewModel(List<DataLayer.Entities.Users.Address> Addressess)
		{
			if (Addressess == null || Addressess != null && Addressess.Count < 0)
			{
				return null;
			}

			List<UserAddressesForShowViewModel> UserAddressesForShowViewModels = new List<UserAddressesForShowViewModel>();

			for (int Index = 0; Index < Addressess.Count; Index++)
			{
				UserAddressesForShowViewModel UserAddressesForShowViewModel = new UserAddressesForShowViewModel()
				{
					City = Addressess[Index].City,
					Detail = Addressess[Index].Detail,
					Mobile = Addressess[Index].Mobile,
					PostalCode = Addressess[Index].PostalCode,
					Shire = Addressess[Index].Shire,
					Name = Addressess[Index].User.Name,
					Family = Addressess[Index].User.Family,
					Active = Addressess[Index].Active
				};

				UserAddressesForShowViewModels.Add(UserAddressesForShowViewModel);
			}

			return UserAddressesForShowViewModels;
		}
		#endregion

		#region (Address Map To Edit User Address View Model)
		public static EditUserAddressViewModel AddressMapToEditUserViewModel(DataLayer.Entities.Users.Address Address)
		{
			return new EditUserAddressViewModel()
			{
				Id = Address.Id,
				UserId = Address.UserId,
				Shire = Address.Shire,
				City = Address.City,
				Detail = Address.Detail,
				Mobile = Address.Mobile,
				PostalCode = Address.PostalCode,
				Active = Address.Active,
			};
		}
		#endregion
	}
}
