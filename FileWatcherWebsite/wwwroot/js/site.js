// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function printLog(logId) {
    // Get the row element
    var row = document.getElementById('log-' + logId);

    if (!row) {
        alert("Row not found for logId: " + logId);
        return;
    }

    // Get table cells
    var cells = row.getElementsByTagName('td');

    // Match headers with cells
    var headers = ['ID', 'File Name', 'Recipient', 'Files Detected', 'Folder Path', 'Sent At'];

    // Open a new window
    var printWindow = window.open('', '', 'height=600,width=800');

    // Write formatted report
    printWindow.document.write('<html><head><title>Email Log</title>');
    printWindow.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css">');
    printWindow.document.write('<style> body { padding:20px; font-family:Arial, sans-serif; } h2 { margin-bottom:20px; } td { padding:8px; } </style>');
    printWindow.document.write('</head><body>');

    printWindow.document.write('<h2>Email Log Record</h2>');
    printWindow.document.write('<table class="table table-bordered">');

    for (var i = 0; i < headers.length; i++) {
        printWindow.document.write('<tr><td><b>' + headers[i] + '</b></td><td>' + cells[i].innerText + '</td></tr>');
    }

    printWindow.document.write('</table>');
    printWindow.document.write('</body></html>');

    printWindow.document.close();
    printWindow.print();
}
