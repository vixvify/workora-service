#Requires -Version 7.4
param(
    [Parameter(Mandatory)][ValidatePattern('^http://127\.0\.0\.1:[0-9]+$')][string]$ApiUrl,
    [Parameter(Mandatory)][string]$Date
)
$ErrorActionPreference = 'Stop'

function Invoke-TestRequest {
    param([string]$Path, [int]$Expected, [string]$Token, [hashtable]$Body, [string]$Code)
    $options = @{ Uri = "$ApiUrl/api/$Path"; SkipHttpErrorCheck = $true; TimeoutSec = 15 }
    if ($Token) { $options.Headers = @{ Authorization = "Bearer $Token" } }
    if ($null -ne $Body) {
        $options.Method = 'Post'
        $options.ContentType = 'application/json'
        $options.Body = $Body | ConvertTo-Json
    }
    $response = Invoke-WebRequest @options
    if ($response.StatusCode -ne $Expected) {
        throw "$Path returned $($response.StatusCode), expected $Expected"
    }
    $result = $response.Content | ConvertFrom-Json
    if ($Code -and ($result.statusCode -ne $Code -or $result.success -ne $false)) {
        throw "$Path did not return the expected error $Code"
    }
    return $result.data
}

function New-TestSession {
    $credentials = @{ email = "$([guid]::NewGuid())@example.invalid"; password = [guid]::NewGuid().ToString() }
    Invoke-TestRequest 'auth/register' 201 -Body ($credentials + @{ name = 'Booking Test' }) | Out-Null
    return (Invoke-TestRequest 'auth/login' 200 -Body $credentials).token
}

Invoke-TestRequest 'bookings' 401 -Code UNAUTHORIZED
Invoke-TestRequest 'spaces?durationHours=0' 400 -Code VALIDATION_ERROR
Invoke-TestRequest 'contact' 503 -Code CONTACT_UNAVAILABLE
$owner = New-TestSession
$other = New-TestSession
Invoke-TestRequest 'admin/branches' 403 $owner -Code FORBIDDEN

$space = '7c020000-0000-4000-8000-000000000011'
$inputData = @{ spaceId = $space; date = $Date; startHour = 11; durationHours = 2 }
$quote = Invoke-TestRequest 'bookings/quote' 200 $owner $inputData
if ($quote.totalAmount -ne 240) { throw 'Unexpected price for two hours at Flex Desk' }
$booking = Invoke-TestRequest 'bookings' 201 $owner ($inputData + @{ expectedTotal = $quote.totalAmount })
if ($booking.paymentMethod -ne 'Mock' -or $booking.paymentStatus -ne 'Success') {
    throw 'Booking did not include successful payment'
}
$path = "bookings/$($booking.id)"
Invoke-TestRequest "$path/calendar" 404 $other -Code BOOKING_NOT_FOUND
Invoke-TestRequest "$path/cancel" 404 $other @{} -Code BOOKING_NOT_FOUND
Invoke-TestRequest 'bookings/quote' 409 $other $inputData -Code SLOT_UNAVAILABLE
Invoke-TestRequest 'bookings' 409 $other $inputData -Code SLOT_UNAVAILABLE
$calendar = Invoke-WebRequest "$ApiUrl/api/$path/calendar" -Headers @{ Authorization = "Bearer $owner" } -TimeoutSec 15
if ([string]$calendar.Headers['Content-Type'] -notmatch 'text/calendar' -or
    $calendar.Content -notmatch "DTSTART:$($Date.Replace('-', ''))T040000Z") {
    throw 'Calendar must use UTC for the 11:00 Bangkok booking'
}
$cancelled = Invoke-TestRequest "$path/cancel" 200 $owner @{}
if ($cancelled.status -ne 'Cancelled') { throw 'Cancellation failed' }
Invoke-TestRequest "$path/calendar" 404 $owner -Code BOOKING_NOT_FOUND
Invoke-TestRequest 'bookings/quote' 200 $other $inputData | Out-Null
Write-Host 'API checks passed for errors, roles, ownership, payment, overlap, calendar and release.'
