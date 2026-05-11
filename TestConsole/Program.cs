using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

Console.OutputEncoding = Encoding.UTF8;

// --- Configuration ---
var apiUrl = Environment.GetEnvironmentVariable("DNN_API_URL") ?? "";
var username = Environment.GetEnvironmentVariable("DNN_USERNAME") ?? "";
var password = Environment.GetEnvironmentVariable("DNN_PASSWORD") ?? "";

if (string.IsNullOrEmpty(apiUrl))
{
    Console.Write("DNN URL (e.g. https://dnn.local): ");
    apiUrl = Console.ReadLine()?.Trim() ?? "";
}
if (string.IsNullOrEmpty(username))
{
    Console.Write("Username (host/superuser): ");
    username = Console.ReadLine()?.Trim() ?? "";
}
if (string.IsNullOrEmpty(password))
{
    Console.Write("Password: ");
    password = Console.ReadLine()?.Trim() ?? "";
}

Console.WriteLine($"\n=== DNN CreatePortal Test ===");
Console.WriteLine($"URL: {apiUrl}");
Console.WriteLine($"User: {username}");

// --- Step 1: Get JWT Token ---
Console.WriteLine($"\n--- Step 1: Login ---");
string accessToken;
try
{
    var loginUrl = $"{apiUrl}/DesktopModules/JwtAuth/API/mobile/login";
    Console.WriteLine($"POST {loginUrl}");
    var loginPayload = JsonConvert.SerializeObject(new { u = username, p = password });
    var loginResponse = DoRequest(loginUrl, "POST", loginPayload, null);
    Console.WriteLine($"Status: {loginResponse.StatusCode}");
    Console.WriteLine($"Response: {loginResponse.Body}");

    if (loginResponse.StatusCode != 200)
    {
        Console.WriteLine("FAILED: Could not authenticate.");
        return;
    }

    var tokenObj = JObject.Parse(loginResponse.Body);
    accessToken = tokenObj["accessToken"]?.ToString() ?? "";
    var displayName = tokenObj["displayName"]?.ToString() ?? "";
    Console.WriteLine($"Authenticated as: {displayName}");
    Console.WriteLine($"Token: {accessToken[..Math.Min(20, accessToken.Length)]}...");
}
catch (Exception ex)
{
    Console.WriteLine($"LOGIN ERROR: {ex.Message}");
    return;
}

// --- Step 2: List current portals ---
Console.WriteLine($"\n--- Step 2: List current portals ---");
try
{
    var cmdUrl = $"{apiUrl}/API/PersonaBar/Command/Cmd";
    Console.WriteLine($"POST {cmdUrl}");
    var cmdPayload = JsonConvert.SerializeObject(new { CmdLine = "list-portals", CurrentPage = -1 });
    var cmdResponse = DoRequest(cmdUrl, "POST", cmdPayload, accessToken);
    Console.WriteLine($"Status: {cmdResponse.StatusCode}");

    var formatted = JToken.Parse(cmdResponse.Body).ToString(Formatting.Indented);
    Console.WriteLine($"Response:\n{formatted}");
}
catch (Exception ex)
{
    Console.WriteLine($"LIST ERROR: {ex.Message}");
}

// --- Step 3: Create portal ---
// --- Step 2b: Get available templates ---
Console.WriteLine($"\n--- Step 2b: Get available templates ---");
try
{
    var tplUrl = $"{apiUrl}/API/PersonaBar/Sites/GetPortalTemplates";
    Console.WriteLine($"GET {tplUrl}");
    var tplResponse = DoRequest(tplUrl, "GET", null, accessToken);
    Console.WriteLine($"Status: {tplResponse.StatusCode}");
    try
    {
        var formatted = JToken.Parse(tplResponse.Body).ToString(Formatting.Indented);
        Console.WriteLine($"Response:\n{formatted}");
    }
    catch
    {
        Console.WriteLine($"Response (raw): {tplResponse.Body}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"TEMPLATES ERROR: {ex.Message}");
}

Console.WriteLine($"\n--- Step 3: Create portal ---");

var testAlias = $"testportal-{DateTime.Now:HHmmss}.local";
Console.Write($"Site alias [{testAlias}]: ");
var inputAlias = Console.ReadLine()?.Trim();
if (!string.IsNullOrEmpty(inputAlias)) testAlias = inputAlias;

Console.Write("Site name [Test Portal Console]: ");
var inputName = Console.ReadLine()?.Trim();
var siteName = string.IsNullOrEmpty(inputName) ? "Test Portal Console" : inputName;

Console.Write("Site template (empty for default, or paste value): ");
var inputTemplate = Console.ReadLine()?.Trim() ?? "";

var createPayload = new
{
    SiteTemplate = inputTemplate,
    SiteName = siteName,
    SiteAlias = testAlias,
    SiteDescription = "Created by test console",
    SiteKeywords = "",
    IsChildSite = false,
    HomeDirectory = "Portals/[PortalID]",
    SiteGroupId = -1,
    UseCurrentUserAsAdmin = true,
    Firstname = "Admin",
    Lastname = "User",
    Username = username,
    Email = $"{username}@test.com",
    Password = password,
    PasswordConfirm = password
};

var createJson = JsonConvert.SerializeObject(createPayload, Formatting.Indented);
Console.WriteLine($"Payload:\n{createJson}");

var createUrl = $"{apiUrl}/API/PersonaBar/Sites/CreatePortal";
Console.WriteLine($"\nPOST {createUrl}");

try
{
    var createResponse = DoRequest(createUrl, "POST", createJson, accessToken);
    Console.WriteLine($"Status: {createResponse.StatusCode}");
    Console.WriteLine($"Headers:");
    foreach (var h in createResponse.Headers)
        Console.WriteLine($"  {h.Key}: {h.Value}");

    if (!string.IsNullOrEmpty(createResponse.Body))
    {
        try
        {
            var formatted = JToken.Parse(createResponse.Body).ToString(Formatting.Indented);
            Console.WriteLine($"Response:\n{formatted}");
        }
        catch
        {
            Console.WriteLine($"Response (raw): {createResponse.Body}");
        }
    }
    else
    {
        Console.WriteLine("Response: EMPTY");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"CREATE ERROR: {ex.Message}");
    if (ex.InnerException != null)
        Console.WriteLine($"Inner: {ex.InnerException.Message}");
}

// --- Step 4: List portals again ---
Console.WriteLine($"\n--- Step 4: List portals after creation ---");
try
{
    var cmdUrl = $"{apiUrl}/API/PersonaBar/Command/Cmd";
    var cmdPayload = JsonConvert.SerializeObject(new { CmdLine = "list-portals", CurrentPage = -1 });
    var cmdResponse = DoRequest(cmdUrl, "POST", cmdPayload, accessToken);
    Console.WriteLine($"Status: {cmdResponse.StatusCode}");

    var formatted = JToken.Parse(cmdResponse.Body).ToString(Formatting.Indented);
    Console.WriteLine($"Response:\n{formatted}");
}
catch (Exception ex)
{
    Console.WriteLine($"LIST ERROR: {ex.Message}");
}

// --- Step 5: Test Extensions/GetInstalledPackages ---
Console.WriteLine($"\n--- Step 5: Test GetInstalledPackages (Module) ---");
try
{
    var extUrl = $"{apiUrl}/API/PersonaBar/Extensions/GetInstalledPackages?packageType=Module";
    Console.WriteLine($"GET {extUrl}");
    var extResponse = DoRequest(extUrl, "GET", null, accessToken);
    Console.WriteLine($"Status: {extResponse.StatusCode}");
    try
    {
        var formatted = JToken.Parse(extResponse.Body).ToString(Formatting.Indented);
        // Show first 2000 chars to avoid flooding console
        if (formatted.Length > 2000)
            Console.WriteLine($"Response (truncated):\n{formatted[..2000]}\n... ({formatted.Length} total chars)");
        else
            Console.WriteLine($"Response:\n{formatted}");
    }
    catch
    {
        Console.WriteLine($"Response (raw): {extResponse.Body}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"EXTENSIONS ERROR: {ex.Message}");
}

Console.WriteLine("\nDone. Press Enter to exit.");
Console.ReadLine();


// --- Helper ---
HttpResult DoRequest(string url, string method, string? payload, string? bearerToken)
{
    var request = WebRequest.Create(url);
    request.ContentType = "application/json; charset=utf-8";
    request.Method = method;
    if (!string.IsNullOrEmpty(bearerToken))
        request.Headers.Add("Authorization", "Bearer " + bearerToken);

    if (method == "POST" && payload != null)
    {
        using var sw = new StreamWriter(request.GetRequestStream());
        sw.Write(payload);
        sw.Flush();
    }

    try
    {
        var response = (HttpWebResponse)request.GetResponse();
        using var sr = new StreamReader(response.GetResponseStream());
        var body = sr.ReadToEnd();
        var headers = new Dictionary<string, string>();
        foreach (string key in response.Headers.AllKeys)
            headers[key] = response.Headers[key] ?? "";
        return new HttpResult((int)response.StatusCode, body, headers);
    }
    catch (WebException ex)
    {
        var httpResp = ex.Response as HttpWebResponse;
        var statusCode = httpResp != null ? (int)httpResp.StatusCode : 0;
        var body = "";
        if (httpResp != null)
        {
            using var sr = new StreamReader(httpResp.GetResponseStream());
            body = sr.ReadToEnd();
        }
        var headers = new Dictionary<string, string>();
        if (httpResp != null)
            foreach (string key in httpResp.Headers.AllKeys)
                headers[key] = httpResp.Headers[key] ?? "";

        Console.WriteLine($"HTTP ERROR {statusCode}");
        if (!string.IsNullOrEmpty(body))
        {
            try
            {
                var formatted = JToken.Parse(body).ToString(Formatting.Indented);
                Console.WriteLine($"Error body:\n{formatted}");
            }
            catch
            {
                Console.WriteLine($"Error body (raw): {body}");
            }
        }
        return new HttpResult(statusCode, body, headers);
    }
}

record HttpResult(int StatusCode, string Body, Dictionary<string, string> Headers);
