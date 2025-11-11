# Ignore SSL certificate errors for localhost
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

$uri = "https://localhost:7005/users"
$body = '{"Username":"test","Password":"test"}'

try {
    $response = Invoke-RestMethod -Method Post -Uri $uri -ContentType "application/json" -Body $body
    Write-Host "User created successfully"
    Write-Host "Response:"
    $response | ConvertTo-Json -Compress
} catch {
    if ($_.Exception.Response) {
        $statusCode = [int]$_.Exception.Response.StatusCode
        Write-Host "Status: $statusCode"
        
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $reader.BaseStream.Position = 0
        $responseBody = $reader.ReadToEnd()
        $reader.Close()
        Write-Host "Response: $responseBody"
    } else {
        Write-Host "Status: Error"
        Write-Host "Error: $($_.Exception.Message)"
    }
}

