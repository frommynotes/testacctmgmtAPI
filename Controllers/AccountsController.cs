using AccountManagementAppService;
using AccountManagementModels;
using Microsoft.AspNetCore.Mvc;
using testacctmgmtAPI.Models;

namespace testacctmgmtAPI.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly AccountAppService _appservice;

        public AccountsController()
        {
            _appservice = new AccountAppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<AccountManagementModels.Account>> GetAllAccounts()
        {
            var accounts =  _appservice.GetAccounts();
            return Ok(accounts);
        }

        [HttpGet("{id:guid}")]
        public ActionResult<AccountManagementModels.Account> GetAccountById(Guid id)
        {
            var account = _appservice.GetAccount(id);

            if (account == null)
            {
                return NotFound();
            }

            return Ok(account);
        }

        [HttpPost]
        public IActionResult CreateAccount([FromBody] Models.AccountViewModel account)
        {
            if (account == null)
            {
                return BadRequest("Account data is required.");
            }

            var newAccount = new AccountManagementModels.Account
            {
                AccountId = Guid.NewGuid(),
                Username = account.Username,
                Password = account.Password
            };

            var created = _appservice.Register(newAccount);

            if (!created)
            {
                return Conflict("Account could not be created.");
            }

            return CreatedAtAction(
                nameof(GetAccountById),
                new { id = newAccount.AccountId },
                newAccount);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult UpdateAccount(Guid id, [FromBody] Models.AccountViewModel account)
        {
            if (account == null)
            {
                return BadRequest("Account data is required.");
            }

            var existingAccount = _appservice.GetAccount(id);

            if (existingAccount == null)
            {
                return NotFound();
            }

            var updatedAccount = new AccountManagementModels.Account
            {
                AccountId = id,
                Username = account.Username,
                Password = account.Password
            };

            _appservice.UpdateUser(updatedAccount);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteAccount(Guid id)
        {
            var existingAccount = _appservice.GetAccount(id);

            if (existingAccount == null)
            {
                return NotFound();
            }

            _appservice.RemoveUser(id);

            return NoContent();
        }

    }
}