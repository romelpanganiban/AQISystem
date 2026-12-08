
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports GemBox.Spreadsheet
Imports GemBox.Spreadsheet.Drawing
Imports WebApplicationVB.BootstrapClassA

''module created by capistrano nov. 2022
Module Module1
    ''>>>>FOR GLOBAL VARIABBLES
    Public constrring As New SqlConnection("Data Source=10.27.32.233;Initial Catalog=AQISDB;Persist Security Info=True;User ID=sa;Password=5dcda45fc424*")

    Public controlnumber As String
    Public processCN As String

    Public fuCasename As String
    Public fuCaseextension As String
    Public fuCasepath As String

    Public fuCasecolumn As String

    Public muCasename As String
    Public mfuCaseextension As String
    Public mfuCasepath As String

    Public mfuCasecolumn As String

    Public deviceNamesArray As String()
    Public deviceNamesArray1 As String()

    ''>>>> path for fileupload doc 1 -5
    Public otherDocs1CD As String
    Public otherDocs2CD As String
    Public otherDocs3CD As String
    Public otherDocs4CD As String
    Public otherDocs5CD As String

    Public otherDocs1columcont As String
    Public otherDocs2columcont As String
    Public otherDocs3columcont As String
    Public otherDocs4columcont As String
    Public otherDocs5columcont As String

    Public RecordDACD As String
    Public ReliabDACD As String

    Public RecordDACDcolumcont As String
    Public ReliabDACDcolumcont As String

    ''>>>> for fileupload  4M
    Public fuOccCCD As String
    Public fuCOccCCD As String
    Public fuOutCCD As String
    Public fuCOutCCD As String

    Public fuOccCcolumcont As String
    Public fuCOccCcolumcont As String
    Public fuOutCcolumcont As String
    Public fuCOutCcolumcont As String
    'added by 13486
    Public fuLotSlipCcolumcont As String
    Public fuWorkRecordCcolumcont As String
    Public fuPMRecordCcolumcont As String
    Public fuInspRecordCcolumcont As String
    Public fuDASheetCcolumcont As String




    Public odtothers1name As String
    Public odtothers1extension As String
    Public odtothers1path As String

    Public odtothers2name As String
    Public odtothers2extension As String
    Public odtothers2path As String

    Public odtothers3name As String
    Public odtothers3extension As String
    Public odtothers3path As String

    Public odtothers4name As String
    Public odtothers4extension As String
    Public odtothers4path As String

    Public odtothers5name As String
    Public odtothers5extension As String
    Public odtothers5path As String

    Public fuRDAname As String
    Public fuRDAextension As String
    Public fuRDApath As String

    Public fuReliabilityname As String
    Public fuReliabilityextension As String
    Public fuReliabilitypath As String




    Public fuOccCname As String
    Public fuOccCextension As String
    Public fuOccCpath As String


    Public fuCOccCCDname As String
    Public fuCOccCCDextension As String
    Public fuCOccCCDpath As String

    Public fuOutCCDname As String
    Public fuOutCCDextension As String
    Public fuOutCCDpath As String

    Public fuCOutCCDname As String
    Public fuCOutCCDextension As String
    Public fuCOutCCDpath As String



    Public updatecontrolnumber As String

    Public andonvar As String
    Public occurencetrendvar As String
    'Public defectmodevar As String
    'Public invonafflotvar As String
    'Public qatvar As String
    'Public xrayvar As String
    'Public lotoutvar As String
    'Public lotsplitvar As String
    'Public hundredinspvar As String
    'Public hundredretestvar As String
    'Public hundredreflowvar As String
    'Public epinsortingvar As String
    'Public other1var As String
    'Public other2var As String
    'Public pmrequestvar As String
    'Public machinestopvar As String
    'Public shipmentbanvar As String
    'Public banissuancevar As String
    'Public other1avar As String




End Module
