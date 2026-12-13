using Microsoft.AspNetCore.Identity;

namespace GreenGateRace1.Servisi
{
    public class SrpskiIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordMismatch() =>
            new IdentityError { Code = nameof(PasswordMismatch), Description = "Trenutna lozinka nije ispravna." };

        public override IdentityError PasswordTooShort(int length) =>
            new IdentityError { Code = nameof(PasswordTooShort), Description = $"Lozinka mora imati najmanje {length} karaktera." };

        public override IdentityError PasswordRequiresDigit() =>
            new IdentityError { Code = nameof(PasswordRequiresDigit), Description = "Lozinka mora sadržati bar jednu cifru." };

        public override IdentityError PasswordRequiresLower() =>
            new IdentityError { Code = nameof(PasswordRequiresLower), Description = "Lozinka mora sadržati bar jedno malo slovo." };

        public override IdentityError PasswordRequiresUpper() =>
            new IdentityError { Code = nameof(PasswordRequiresUpper), Description = "Lozinka mora sadržati bar jedno veliko slovo." };

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new IdentityError { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Lozinka mora sadržati bar jedan specijalni znak." };

        public override IdentityError DuplicateUserName(string userName) =>
            new IdentityError { Code = nameof(DuplicateUserName), Description = "Nalog sa ovom email adresom već postoji." };

        public override IdentityError DuplicateEmail(string email) =>
            new IdentityError { Code = nameof(DuplicateEmail), Description = "Nalog sa ovom email adresom već postoji." };

        public override IdentityError InvalidEmail(string? email) =>
            new IdentityError { Code = nameof(InvalidEmail), Description = "Email adresa nije ispravna." };

        public override IdentityError InvalidUserName(string? userName) =>
            new IdentityError { Code = nameof(InvalidUserName), Description = "Korisničko ime nije ispravno." };

        public override IdentityError DefaultError() =>
            new IdentityError { Code = nameof(DefaultError), Description = "Došlo je do greške. Pokušajte ponovo." };
    }
}
