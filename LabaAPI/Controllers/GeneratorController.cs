using LabaAPI.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabaAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/generator")]
public class GeneratorController : Controller
{
    /// <summary>
    /// Method to generate contract in PDF format
    /// </summary>
    /// <param name="contract">Information to generate contract</param>
    /// <response code="200">PDF file of contract</response>
    /// <response code="400">Information about error</response>
    [HttpPost("gen")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Generate([FromBody] Contract contract)
    {
        var generator = new Generator(contract);

        var result = await generator.Generate();

        if (result.Result != Result.Success)
        {
            return BadRequest(new { message = result.Text });
        }

        var fileStream = new FileStream(result.Text, FileMode.Open, FileAccess.Read);
        var fileName = Path.GetFileName(result.Text);

        var fileResult = new FileStreamResult(fileStream, "application/pdf")
        {
            FileDownloadName = fileName
        };

        return fileResult;
    }
}