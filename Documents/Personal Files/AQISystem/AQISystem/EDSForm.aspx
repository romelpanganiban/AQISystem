<%@ Page Title="EDSForm" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EDSForm.aspx.vb" Inherits="AQISystem.EDSForm" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .qais-form {
            width: 63%;
            margin: 20px auto;
            font-family: Arial, sans-serif;
            font-size: 14px;
        }

        .form-header {
            text-align: center;
            border: 2px solid #000;
            padding: 10px;
            margin-bottom: 20px;
        }

        .form-header h2 {
            margin: 0;
            font-weight: bold;
        }

        .top-row {
            display: flex;
            justify-content: space-between;
            margin-bottom: 15px;
        }
        .field-group {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .field-group label {           
            margin-bottom: 0;
        }

        .field-group .form-control {
            width: 200px;
            height: 34px;
        }
        .field-group input {
            width: 200px;
        }

        .process-section {
            border-bottom: 1px solid #000;
            padding: 8px;
            margin-bottom: 5px;
            width: 100%;
        }

        .process-section .row {
            display: flex;
            gap: 8px;
            margin-bottom: 5px;
            align-items: center;
        }

        .process-section input {
            width: 100%;
        }

        .section {
            border: 2px solid #000;
            display: flex;
            margin-bottom: 15px;
        }

        .vertical-title {
            writing-mode: vertical-rl;
            text-orientation: mixed;
            border-right: 1px solid #000;
            padding: 10px;
            text-align: center;
            min-width: 40px;
        }

        .section-content {
            flex: 1;
        }

        .grid-row {
            display: flex;
            /*align-items: flex-start;*/
        }

        .box {
            border: 1px solid #000;
            min-height: 90px;
            padding: 5px;
        }

        .col-3 {
            width: 25%;
        }

        .col-7 {
            width:58.333%;
        }
        .col-2 {
            width: 16.667%;
        }
        .col-9 {
            width: 75%;
        }

        .box label {
            display: block;
            /*font-weight: bold;*/
            margin-bottom: 5px;
        }

        .action-section {
            display: grid;
            grid-template-columns: 2fr 3fr 3fr 1.5fr;
        }

        .andon-box {
            border: 1px solid #000;
            padding: 5px 15px;
            display: inline-block;
        }

        .radio-item {
            margin-right: 20px;
        }
        .andon-grid {
            display: flex;
            width: 300px;
            margin-top: 10px;
        }

        .grid-box {
            flex: 1;
            height: 50px;
            border: 1px solid #000;
        }

        .grid-box:not(:first-child) {
            border-left: none; /* prevents double borders */
        }
        .action-box {
            border-right: 1px solid #000;
            min-height: 150px;
            padding: 10px;
        }

        .action-box:last-child {
            border-right: none;
        }

        .action-box h4 {
            margin-top: 0;
            text-align: center;
        }

        .top-section {
            display: flex;
            align-items: flex-start; /* Prevent stretching */
        }

        .col-6 {
            flex: 0 0 50%;
        }

        .col-3 {
            flex: 0 0 25%;
        }
        .col-4{
            flex: 0 0 33.333%;
        }
        .side-panel {
            flex: 0 0 15%;
            /*border: 1px solid #000;*/
            display: flex;
            flex-direction: column;
        }

        .panel-section {
            padding: 5px;
            border: 1px solid #000;
            height: 100px;
            text-align: center;
        }

        .panel-row {
            display: flex;
            align-items: center;
            border: 1px solid #000;*/
        }

        .panel-row span {
            width: 40px;
            padding: 3px;
        }

        .panel-row input {
            flex: 1;
            border: none;
        }
        .issued-column {
            display: flex;
            flex-direction: column;
            /*border: 1px solid #000;*/
            padding: 0;
        }

        .issued-column .field-group {
            display: flex;
            flex-direction: column;
            border-bottom: 1px solid #000;
            padding: 4px;
        }

        .issued-column .field-group:last-child {
            border-bottom: none;
        }

        .issued-column label {
            font-size: 12px;
            margin-bottom: 2px;
            font-weight: normal;
        }

        .issued-column input {
            border: none;
            width: 100%;
            background: transparent;
        }

        .issued-column input:focus {
            outline: none;
        }
        .radio-row {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-top: 10px;
        }

        #remarks {
            width: 330px;
        }
        .instruction {
            font-size: 12px;           
            text-align: center;
            font-weight: bold;
        }
        .checkbox-item {
            text-align: center;
            border-bottom: 1px solid #000;
            padding: 8px;
        }
        .check-item {
            text-align: center;
            /*border-bottom: 1px solid #000;*/
            /*padding: 5px;*/
        }
         .lot-treatment-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 6px 5px;
            align-items: center;
        }

        .check-item label {
            display: flex;
            align-items: center;
            gap: 4px;
            white-space: nowrap;
            font-weight: 400;
        }

        .others-row {
            display: flex;
            align-items: center;
            gap: 10px;
            grid-column: span 2;
        }

        .temp-action-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 6px 5px;
            align-items: center;
        }
        .lot-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 12px;
        }

        .lot-table th,
        .lot-table td {
            border: 1px solid #000;
            padding: 4px;
            vertical-align: middle;
        }

        .lot-table th {
            text-align: center;
            background: #f5f5f5;
        }

        .lot-table input[type="text"],
        .lot-table input[type="number"],
        .lot-table input[type="date"]{
            display: flex;
            width: 100%;
            border: none;
            outline: none;
        }
        
        .lot-table label {
            margin-right: 8px;
            white-space: nowrap;
        }

        .objectmachine {
            display: flex;
            gap: 8px;
            align-items: center;
            margin-bottom: 5px;
        }
        .affected-lot-table {
        width: 100%;
        border-collapse: collapse;
        font-family: Arial, sans-serif;
        }

        .affected-lot-table td,
        .affected-lot-table th {
            border: 1px solid #000;
            padding: 8px;
            vertical-align: middle;
        }

        .label-col {
            width: 23%;
            white-space: nowrap;
        }

        .colon-col {
            width: 3%;
            text-align: center;
        }

        .content-col {
            width: 53%;
        }

        .sign-col {
            width: 12%;
            text-align: center;
            vertical-align: top;
        }

        .radio-group {
            display: inline-flex;
            gap: 15px;
            align-items: center;
        }

        .form-input {
            border: none;
            border-bottom: 1px solid #000;
            width: 260px;
        }

        .stamp-area {
            height: 150px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-top: 1px solid #000;
        }
        label {
            font-weight: 500;
        }
            .lot-judgment-table {
        width: 100%;
        border-collapse: collapse;
        font-family: Arial, sans-serif;
        font-size: 14px;
        }

        .lot-judgment-table td,
        .lot-judgment-table th {
            border: 1px solid #000;
            padding: 5px 8px;
            vertical-align: middle;
        }

        .center {
            text-align: center;
        }

        .target-box {
            border: 2px solid #000;
            border-radius: 15px;
            padding: 8px;
            text-align: center;
            font-weight: bold;
        }

        .target-box .hours {
            font-size: 28px;
        }

        .judgment {
            font-size: 28px;
            font-weight: bold;
            text-align: center;
            padding: 15px;
        }

        .approval-table {
            width: 100%;
            border-collapse: collapse;
        }

        .approval-table td {
            border: 1px solid #000;
            height: 90px;
            vertical-align: bottom;
            padding: 5px;
        }

        .circle {
            display: inline-flex;
            width: 40px;
            height: 40px;
            border: 3px solid #000;
            border-radius: 50%;
            align-items: center;
            justify-content: center;
        }
        .countermeasure-table {
            width: 100%;
            border-collapse: collapse;
            font-family: Arial, sans-serif;
            font-size: 14px;
        }

        .countermeasure-table th,
        .countermeasure-table td {
            border: 1px solid #000;
            padding: 4px;
            vertical-align: top;
        }

        .section-title {
            font-weight: bold;
            margin-bottom: 10px;
            font-size: 18px;
        }

        .responsible-process {
            margin-left: 20px;
            margin-bottom: 5px;
        }

        .line-area {
            width: 100%;
            height: 180px;
            /*background-image: repeating-linear-gradient(
                transparent,
                transparent 25px,
                #666 25px,
                #666 26px
            );*/
        }

        .attachment-row {
            padding: 8px;
            text-align: center;
        }

        .attachment-row label {
            margin: 0 5px;
        }

        .small-col {
            width: 90px;
        }
        .cause-row {
            display: flex;
            align-items: center;
            /*gap: 15px;*/
            flex-wrap: wrap; /* remove if you never want wrapping */
        }

        .cause-item {
            /*display: flex;*/
            align-items: center;
            gap: 5px;
        }

        .cause-item select {
            width: 100%;
            height: 30px;
        }
        .effect-table {
            width: 100%;
            border-collapse: collapse;
            font-family: Arial, sans-serif;
            font-size: 14px;
            margin-top: 15px;
        }

        .effect-table th,
        .effect-table td {
            border: 1px solid #000;
            padding: 5px;
            vertical-align: top;
        }

        .effect-header {
            font-weight: bold;
        }

        .radio-group {
            display: inline-flex;
            gap: 15px;
            align-items: center;
        }

        .text-center {
            text-align: center;
        }

        .small-col {
            width: 80px;
        }

        .judgment-cell {
            white-space: nowrap;
            text-align: left;
            vertical-align: middle;
        }

        .approval-section {
            width: 100%;
            border-collapse: collapse;
            font-family: Arial, sans-serif;
        }

        .approval-section td,
        .approval-section th {
            border: 1px solid #000;
            padding: 6px;
        }

        .left-panel {
            width: 30%;
        }

        .approval-panel {
            width: 70%;
        }

        .radio-inline {
            display: inline-flex;
            gap: 10px;
            align-items: center;
        }

        .signature-box {
            height: 150px;
            vertical-align: bottom;
        }

        .time-row {
            margin-top: 80px;
        }
        input, select, textarea {
            max-width: 100% !important;
        }
    </style>

    <div class="navbar navbar-inverse navbar-fixed-top" id="navBarContainer" runat="server">
        <div class="container">
            <div class="navbar-header">                
                <asp:Image ID="Image1" ImageUrl="~/Resources/ROHM_LOGO.png" runat="server" Height="51px" Width="64px" />
                <asp:Label ID="labelId" runat="server" Font-Bold="True" Font-Names="Century Gothic" Font-Overline="False" Font-Size="Medium" ForeColor="White">Abnormal Quality Information System</asp:Label>
            </div>
            <div class="navbar-collapse collapse">                
                <ul class="nav navbar-nav navbar-right">
                    <% If Session("EmpNo") = Nothing%>
                            <li><a runat="server" href="~/EDSLogin">Log in</a></li>
                    <% Else %>
                            <li><a runat="server" href="~/EDSLogin">Log out</a></li>
                    <% End If %>
                </ul>
            </div>
        </div>
    </div>
    <div class="qais-form">
        <!-- Header -->
        <div class="form-header">
            <h2>Quality Abnormality Information Sheet</h2>
        </div>

        <!-- Top Information -->
        <div class="top-row">
            <div class="field-group">
                <label for="controlno">Con'l No.</label>

                <select id="controlno" class="form-control">
                    <option value="">-- Select --</option>
                    <option value="AT">AT - Testing</option>
                    <option value="IM">IM - Marking</option>
                    <option value="IC">IC - Incoming</option>
                    <option value="AF">AF - Assy Feedback</option>
                </select>
            </div>

            <div class="andon-container">
                <div class="andon-section">
                    <label>ANDON</label>

                    <div class="andon-box">
                        <span class="radio-item">
                            <input type="radio" name="andon" id="yes"/> Yes
                        </span>

                        <span class="radio-item">
                            <input type="radio" name="andon" id="no"/> No
                        </span> 
                    </div>
                </div>

                <div class="andon-grid">
                    <div class="grid-box"><label id="andonrequestor"></label></div>
                    <div class="grid-box"><label id="glapproved"></label></div>
                    <div class="grid-box"></div>
                    <%--<div class="grid-box"></div>
                    <div class="grid-box"></div>--%>
                </div>
            </div>
        </div>

        <!-- Process Information -->
        <div class="process-section">
            <h4 style="font-weight: bold;">&lt;Discovery Process&gt;</h4>
            <div class="row">
                <label for="location">Location</label>
                <select id="locationDP" class="form-control">
                    <option value="">-- Select --</option>
                </select>                  
                <label for="dept">Dept</label>
                <select id="dept" class="form-control">
                    <option value="">-- Select --</option>
                </select>
                <label for="sec">Sec</label>
                <select id="sec" class="form-control">
                    <option value="">-- Select --</option>
                </select>                    
                <label for="process">Process</label>
                <select id="process" class="form-control">
                    <option value="">-- Select --</option>
                </select>              
                <label for="mc">M/C</label>
                <select id="mc" class="form-control">
                    <option value="">-- Select --</option>
                </select>                   
            </div>
        </div>
        <div class="process-section">
            <h4 style="font-weight: bold;">&lt;Feedback Process&gt;</h4>
            <div class="row">
                <label for="feedbackprocess">Location</label>
                <select id="locationFP" class="form-control">
                    <option value="">-- Select --</option>
                </select>
                <label for="dept">Dept</label>
                <select id="department" class="form-control">
                    <option value="">-- Select --</option>
                </select>
                <label for="sec">Sec</label>
                <select id="section" class="form-control">
                    <option value="">-- Select --</option>
                </select>
                <label for="process">Process</label>
                <select id="processFP" class="form-control">
                    <option value="">-- Select --</option>
                </select>
                <label for="mcFP">M/C</label>
                <select id="mcFP" class="form-control">
                    <option value="">-- Select --</option>
                </select>
            </div>
        </div>

   
        <!-- Occurrence Condition -->
        <div class="section occurrence-section">
            <div class="vertical-title">
                Occurrence Condition
            </div>

            <div class="section-content">
                <div class="grid-row">
                    <div class="box col-9">
                        <label for="case">&lt;Case&gt;</label>
                        <select id="case" class="form-control">
                            <option value="">Select</option>
                        </select>
                    </div>
                    <div class="box col-3">
                        <label for="date">&lt;Occurence Date&gt;</label>
                        <input type="date" id="date" class="form-control">
                    </div>                  
                </div>

                <div class="grid-row">
                    <div class="box col-4">
                        <label for="package">&lt;Package&gt;</label>
                        <select id="package" class="form-control">
                            <option value="value">Select</option>
                        </select>
                    </div>

                    <div class="box col-4">
                        <label>&lt;Device&gt;</label>
                        <%--<input type="text" id="device" class="form-control" disabled>--%>
                        <label id="deviceFP"></label>
                    </div>

                    <div class="box col-4">
                        <label>&lt;Lot No.&gt;</label>
                        <%--<input type="text" id="lotno" class="form-control" disabled>--%>
                        <label id="lotnoFP"></label>
                    </div>

                   
                </div>

                <div class="grid-row">
                    <div class="box col-3">
                        <label>&lt;Occurrence Rate&gt;</label>
                       <%-- <input type="text" class="form-control" disabled>--%>
                        <label id="occurencerateFP"></label>
                    </div>

                    <div class="box col-9">
                        <label>&lt;Condition and Trend&gt;</label>
                        <%--<input type="text" class="form-control" id="conditionandtrend" disabled style="max-width:650px;">--%>
                        <label id="conditiontrend"></label> 

                        <div class="radio-row">
                            <label>Occurence Trend: </label>                       
                            <span class="radio-item">
                                <input type="radio" name="andon" id="foundOT"/> Found
                            </span>
                            <span class="radio-item">
                                <input type="radio" name="andon" id="notfoundOT"/> Not Found
                            </span> 
                            <input type="text" class="form-input" id="remarksOT" placeholder="remarks">
                        </div>
                    </div>                    
                </div>
            </div>
            <div class="box col-2">
                <div class="issued-column">
                    <div class="side-panel">
                        <div class="panel-section">
                            <label>Issued By</label>
                            <input type="text" id="issuedby" class="form-control">
                        </div>

                        <div class="panel-row">
                            <span>Time</span>
                            <input type="time" class="form-control">
                        </div>                        
                    </div>
                </div>
            
                <div class="panel-section">
                    <label>Process In-charge</label>
                    <%--<input type="text" class="form-control">--%>
                    <div class="stamp-area"></div>
                </div>

                <div class="panel-row">
                    <span>Time</span>
                    <input type="time" class="form-control">
                </div>
            </div>
        </div>

        <div class="instruction">
            <p>*Follow Abnormality Treatment Route in QCPT. *Report to QC if the mode is unknown.</p>
            <p>*In case of critical mode, issue "Defect Analysis Sheet" and then ban the label issuance. The lot treatment can be initiated only after QC confirmation.</p>
        </div>
        
        <h4 style="font-weight: bold;">&lt;Responsible Process&gt;</h4>
        <!-- Action Section -->
        <div class="section action-section">           
            <div class="action-box">
                <h4>&lt;Defect Mode&gt;</h4>
                <div class="checkbox-item">
                    <input type="checkbox" id="criticalDM"/> Critical
                    <input type="checkbox" id="majorDM"/> Major
                    <input type="checkbox" id="minorDM"/> Minor
                </div>
                <p style="text-align: center;">&lt;Investigation on Affected Lot&gt;</p>
                <div class="radio-item" style="text-align: center;">
                    <input type="radio" name="need" id="needIAL"/> Need
                    <input type="radio" name="noneed" id="noneedIAL"/> No Need
                </div>
            </div>

           <div class="action-box">
            <h4>&lt;Lot Treatment&gt;</h4>

            <div class="check-item">
                <div class="lot-treatment-grid">
                    <label><input type="checkbox" id="inspectionLT"> 100% Inspection</label>
                    <label><input type="checkbox" id="xrayLT"> X-Ray</label>
                    <label><input type="checkbox" id="epinsortingLT"> E-pin Sorting</label>
                    <label><input type="checkbox" id="lotslipLT"> Lot Slip</label>

                    <label><input type="checkbox" id="qatLT"> QAT</label>
                    <label><input type="checkbox" id="reflowLT"> 100% Reflow</label>
                    <label><input type="checkbox" id="retestLT"> 100% Retest</label>
                    <label><input type="checkbox" id="lotoutLT"> Lot Out</label>

                    
                </div>
                <div class="others-row">
                    <label><input type="checkbox" id="othersLT"> Others</label>
                    <input type="text" class="form-control" id="specifyothersLT" placeholder="Specify Others">
                </div>
          
                <div class="others-row" style="margin-top: 5px;">
                    <label><input type="checkbox" id="othersLT1"> Others</label>
                    <input type="text" class="form-control" id="specifyothersLT1" placeholder="Specify Others">
                </div>
            </div>
        </div>


        <div class="action-box">
            <h4>&lt;Temporary Action&gt;</h4>
            <div class="check-item">
                <div class="temp-action-grid">
                    <label><input type="checkbox" id="pmrequestTA"> PM Request</label>
                    <label><input type="checkbox" id="banlabelissuanceTA"> Ban Label Issuance</label>
                    <label><input type="checkbox" id="machinestopTA"> Machine Stop</label>
                    <label><input type="checkbox" id="shipmentbannedTA"> Shipment Banned</label>
                 
                    <div class="others-row">
                        <label><input type="checkbox" id="othersTA"> Others</label>
                        <input type="text" class="form-control" id="specifyothersTA" placeholder="Specify Others">
                    </div>
                           
                </div>
            </div>
        </div>

        <div class="action-box">
            <div class="panel-section" style="height: 120px;">
                <label>Instructed By</label>
                <div class="stamp-area" id="instructedStamparea"></div>
            </div>

            <div class="panel-row">
                <span>Time</span>
                <input type="time" class="form-control" id="timeinstructed">
            </div>  
        </div>

        
    </div>

    <h4 style="font-weight: bold;">&lt;Lot Treatment Result&gt;</h4>
    <div class="objectmachine">
        <label>Object Machine: </label> 
        <input type="text" class="form-control" id="objectmachine" style="max-width: 50%;">
        <label>*No need to fill up if there is no hasuu split</label>
    </div>
    <table class="table table-bordered lot-table">
        <thead>
            <tr>
                <th>Discovery Lot</th>
                <th>PD Date</th>
                <th>Package</th>
                <th>Device Name</th>
                <th>Lot No.</th>
                <th>Qty</th>
                <th>NG Qty</th>
                <th>Hasuu Split?</th>
                <th>Hasuu Recalled</th>
                <th>Hasuu Qty.</th>
                <th>NG Qty.</th>
                <th>Remarks</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>

                <!-- Hasuu Split -->
                <td>
                    <label>
                        <input type="radio" name="hasuuSplit_1" value="Yes"> Yes
                    </label>
                    <label class="ms-2">
                        <input type="radio" name="hasuuSplit_1" value="No"> No
                    </label>
                </td>

                <!-- Hasuu Recalled -->
                <td>
                    <label>
                        <input type="radio" name="hasuuRecalled_1" value="Done"> Done
                    </label>
                    <label class="ms-2">
                        <input type="radio" name="hasuuRecalled_1" value="NotDone"> Not Done
                    </label>
                </td>

                <!-- Hasuu Qty -->
                <td>
                    <input type="text" class="form-control" name="hasuuQty_1">
                </td>

                <!-- NG Qty -->
                <td>
                    <input type="text" class="form-control" name="ngQty_1">
                </td>

                <!-- Remarks -->
                <td>
                    <input type="text" class="form-control" name="remarks_1">
                </td>
            </tr>
        </tbody>

    </table>


    <table class="affected-lot-table">
        <tr>
            <td class="label-col">
                * Identification of Affected Lots
            </td>
            <td class="colon-col">:</td>
            <td class="content-col">
                (
                From:
                <input type="text" class="form-input">
                &nbsp;&nbsp;
                To:
                <input type="text" class="form-input">
                )
            </td>
            <td class="sign-col" rowspan="5">
                <strong>Treatment In-charge</strong>

                <div class="stamp-area">
                    Stamp / Signature
                </div>

                <div style="margin-top:10px;">
                    Time
                    <input type="time" style="width:97px; font-size: 13px;">
                </div>
            </td>
        </tr>

        <tr>
            <td>* Basis for Identification</td>
            <td>:</td>
            <td>
                (
                <input type="text" class="form-input" value="Occurence Trend" style="width:300px;">
                )
            </td>
        </tr>

        <tr>
            <td>* Necessity to retrieve shipped out lots</td>
            <td>:</td>
            <td>
                (
                <span class="radio-group">
                    <label>
                        <input type="radio" name="retrieve" value="No">
                        No
                    </label>

                    <label>
                        <input type="radio" name="retrieve" value="Need">
                        Need
                    </label>
                </span>

                <%--&nbsp;&nbsp; Need → Issue "Retrieval Request"--%>

                &nbsp;&nbsp; Date Issued:
                <input type="text" style="width:120px;">

                &nbsp;&nbsp; In-charge:
                <input type="text" style="width:200px;">
                )
            </td>
        </tr>

        <tr>
            <td>* Recording document attached</td>
            <td>:</td>
            <td>
                (
                <label><input type="checkbox"> Lot Slip</label>
                &nbsp;

                <label><input type="checkbox"> Work Record</label>
                &nbsp;

                <label><input type="checkbox"> PM Record</label>
                &nbsp;

                <label><input type="checkbox"> Inspection Record</label>
                &nbsp;

                <label><input type="checkbox"> Defect Analysis Sheet</label>
                )
            </td>
        </tr>

        <tr>
            <td>* Other document attached</td>
            <td>:</td>
            <td>
                (
                <input type="text" class="form-input" style="width:90%;">
                )
            </td>
        </tr>
    </table>


    <table class="lot-judgment-table">
        <tr>
            <td colspan="3" style="border:none; font-weight:bold;font-size: 18px;">
                「Lot Judgment」
            </td>

            <td rowspan="6" style="width:35%;">
                <div class="target-box">
                    Target
                    <span class="hours">24hrs</span>
                    <br>
                    From Discovery to Identification of
                    Affected Range and Treatment
                </div>

                <table class="approval-table">
                    <tr>
                        <th>Process In-charge</th>
                        <th>QC In-charge</th>
                        <th>QC Manager</th>
                    </tr>
                    <tr>
                        <td>Time :</td>
                        <td>Time :</td>
                        <td>Time :</td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td>Reliability</td>
            <td><input type="text" class="form-input" style="width: 90%"/></td>
            <%--<td class="center">
                OK &nbsp;&nbsp; • &nbsp;&nbsp; NG
            </td>--%>
           <td class="center">
                <label>
                    <input type="radio" name="sortingResult" value="OK">
                    OK
                </label>

                &nbsp;&nbsp;

                <label>
                    <input type="radio" name="sortingResult" value="NG">
                    NG
                </label>
            </td>
        </tr>

        <tr>
            <td>Sorting</td>
            <td>
                N =
                <input type="text" style="width:80px">

                pcs

                Pn =
                <input type="text" style="width:80px">

                pcs
            </td>
            <td class="center">
                <label>
                    <input type="radio" name="sortingResult" value="OK">
                    OK
                </label>

                &nbsp;&nbsp;

                <label>
                    <input type="radio" name="sortingResult" value="NG">
                    NG
                </label>
            </td>
        </tr>

        <tr>
            <td>Identification of Occurrence Cause</td>
            <td><input type="text" class="form-input" style="width: 90%"/></td>
            <%--<td class="center">
                OK &nbsp;&nbsp; • &nbsp;&nbsp; NG
            </td>--%>
            <td class="center">
                <label>
                    <input type="radio" name="sortingResult" value="OK">
                    OK
                </label>

                &nbsp;&nbsp;

                <label>
                    <input type="radio" name="sortingResult" value="NG">
                    NG
                </label>
            </td>
        </tr>

        <tr>
            <td>Lifting of Banned Label</td>
            <td><input type="text" class="form-input" style="width: 90%"/></td>
           <%-- <td class="center">
                OK &nbsp;&nbsp; • &nbsp;&nbsp; NG
            </td>--%>
            <td class="center">
                <label>
                    <input type="radio" name="sortingResult" value="OK">
                    OK
                </label>

                &nbsp;&nbsp;

                <label>
                    <input type="radio" name="sortingResult" value="NG">
                    NG
                </label>
            </td>
        </tr>

        <tr>
            <td colspan="3" class="judgment text-center">
                <strong>Lot Judgment :</strong>

                <label class="mx-3">
                    <input type="radio" name="lotJudgment" value="Go">
                    Go
                </label>

                <label class="mx-3">
                    <input type="radio" name="lotJudgment" value="Lot Out">
                    Lot Out
                </label>
            </td>
        </tr>
    </table>



    <div class="section-title">
        「Defect Cause and Countermeasure」
    </div>

    <div class="responsible-process">
        Responsible Process:
        <input type="text" style="width:300px;border:none;border-bottom:1px solid #000;">
    </div>

    <table class="countermeasure-table">
        <thead>
            <tr>
                <th width="40%">Occurrence Cause</th>
                <th width="40%">Countermeasure for Occurrence Cause</th>
                <th class="small-col">In-charge</th>
                <th class="small-col">Deadline</th>
            </tr>
        </thead>

        <tbody>
            <tr>
                <td>
                    <textarea class="line-area" style="max-width: 100%; height: 181px;"></textarea>
                </td>
                <td>
                    <textarea class="line-area" style="max-width: 100%; height: 181px;"></textarea>
                </td>
                <td>
                    <%--<input type="text" class="form-control">--%>
                    <label></label>
                </td>
                <td>
                    <input type="date" class="form-control">
                </td>
            </tr>

            <tr>
                <td class="attachment-row">
                    Attached Doc.
                    (
                    <label><input type="radio" name="occurDoc"> None</label>
                    <label><input type="radio" name="occurDoc"> Yes</label>

                    No.
                    <input type="text" style="width:100px;">
                    )
                </td>

                <td class="attachment-row">
                    (
                    Attached Doc.
                    <label><input type="radio" name="occurAttach"> With</label>
                    <label><input type="radio" name="occurAttach"> Without</label>
                    )
                </td>

                <td></td>
                <td></td>
            </tr>

            <tr>
                <th>Outflow Cause</th>
                <th>Countermeasure for Outflow Cause</th>
                <th>In-charge</th>
                <th>Deadline</th>
            </tr>

            <tr>
                <td>
                    <textarea class="line-area" style="max-width: 100%; height: 181px;"></textarea>
                </td>
                <td>
                    <textarea class="line-area" style="max-width: 100%; height: 181px;"></textarea>
                </td>
                <td>
                    <%--<input type="text" class="form-control">--%>
                    <label></label>
                </td>
                <td>
                    <input type="date" class="form-control">
                </td>
            </tr>

            <tr>
                <td class="attachment-row">
                    Attached Doc.
                    (
                    <label><input type="radio" name="outDoc"> None</label>
                    <label><input type="radio" name="outDoc"> Yes</label>

                    No.
                    <input type="text" style="width:100px;">
                    )
                </td>

                <td class="attachment-row">
                    (
                    Attached Doc.
                    <label><input type="radio" name="outAttach"> With</label>
                    <label><input type="radio" name="outAttach"> Without</label>
                    )
                </td>

                <td></td>
                <td></td>
            </tr>
        </tbody>
    </table>


    <p>4M Analysis ***Selecting applicable number from the list in the right*** </p>
    <strong>Occurrence Cause</strong>
    <div class="cause-row">       
        <div class="col-3 cause-item">
            <label>Man :</label>
            <select>
                <option>Select</option>
                <option value="ignoranceoftherule">Ignorance of the rule</option>
                <option value="violationoftherule">Violation of the rule</option>
                <option value="carelessmistake">Careless Mistake</option>
                <option value="obeyedtheruleyetoccured">Obeyed the rule yet occured</option>
                <option value="adjustmentmiss">Adjustment Miss</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>M/C :</label>
            <select>
                <option>Select</option>
                <option value="suddenng">Sudden NG</option>
                <option value="chronic">Chronic</option>
                <option value="countermeasurepending">Countermeasure Pending</option>
                <option value="adjustmentmiss">Adjustment Miss</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>Method :</label>
            <select>
                <option>Select</option>
                <option value="rulesexist">Rules Exist</option>
                <option value="noruleexist">No rule exist</option>
                <option value="ruleinsufficient">Rule Insufficient</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>Mat'l :</label>
            <select>
                <option>Select</option>
                <option value="nospec">No Spec</option>
                <option value="withinspec">Within Spec</option>
                <option value="outsidespec">Outside Spec</option>
                <option value="expired">Expired</option>
                <option value="wrongdesignselection">Wrong design / Selection</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>
    </div>
    <br />
    <strong>Outflow Cause</strong>
    <div class="cause-row">
        <div class="col-3 cause-item">
            <label>Man :</label>
            <select>
                <option>Select</option>
                <option value="ignoranceoftherule">Ignorance of the rule</option>
                <option value="violationoftherule">Violation of the rule</option>
                <option value="carelessmistake">Careless Mistake</option>
                <option value="obeyedtheruleyetoccured">Obeyed the rule yet occured</option>
                <option value="adjustmentmiss">Adjustment Miss</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>M/C :</label>
            <select>
                <option>Select</option>
                <option value="suddenng">Sudden NG</option>
                <option value="chronic">Chronic</option>
                <option value="countermeasurepending">Countermeasure Pending</option>
                <option value="adjustmentmiss">Adjustment Miss</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>Method :</label>
            <select>
                <option>Select</option>
                <option value="rulesexist">Rules Exist</option>
                <option value="noruleexist">No rule exist</option>
                <option value="ruleinsufficient">Rule Insufficient</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>

        <div class="col-3 cause-item">
            <label>Mat'l :</label>
            <select>
                <option>Select</option>
                <option value="nospec">No Spec</option>
                <option value="withinspec">Within Spec</option>
                <option value="outsidespec">Outside Spec</option>
                <option value="expired">Expired</option>
                <option value="wrongdesignselection">Wrong design / Selection</option>
                <option value="notapplicable">Not applicable</option>
            </select>
        </div>
    </div>


    <table class="effect-table">
        <tr>
            <th colspan="2" class="effect-header">
                Effect Confirmation:

                <span class="radio-group">
                    <label>
                        <input type="radio" name="effectConfirmation" value="Need">
                        Need
                    </label>

                    <label>
                        <input type="radio" name="effectConfirmation" value="NoNeed">
                        No Need
                    </label>
                </span>

                &nbsp;&nbsp;
                《All critical and major case are subject to effect checking》
            </th>

            <th class="small-col">Date Done</th>
            <th class="small-col">In-charge</th>
            <th class="small-col">Judgment</th>
        </tr>

        <tr>
            <td style="width:35%;">
                <strong>《Detail of Implementation》</strong>
                <textarea class="line-area" style="max-width: 100%;"></textarea>
            </td>

            <td style="width:35%;">
                <strong>《Confirmation Result》</strong>
                <textarea class="line-area" style="max-width: 100%;"></textarea>
            </td>

            <td>
                <input type="date" style="width:100%;">
            </td>

            <td>
                <%--<input type="text" style="width:100%;">--%>
                <label></label>
            </td>

            <td class="judgment-cell">
                <label style="display:block; margin-bottom:8px;">
                    <input type="radio" name="judgment" value="Passed">
                    Passed
                </label>

                <label style="display:block;">
                    <input type="radio" name="judgment" value="Failed">
                    Failed
                </label>
            </td>
        </tr>
    </table>

    <table class="approval-section">
        <tr>
            <!-- Left Side -->
            <td class="left-panel" style="vertical-align: top;">
                <table style="width:100%; border-collapse:collapse;">
                    <tr>
                        <td style="width:50%;">
                            Effect Checking in a Long Run :
                        </td>
                        <td>
                            <label>
                                <input type="radio" name="longRun" value="Need">
                                Need
                            </label>

                            <label style="margin-left:15px;">
                                <input type="radio" name="longRun" value="NoNeed">
                                No Need
                            </label>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            Standardization :
                        </td>
                        <td>
                            <label>
                                <input type="radio" name="standardization" value="Need">
                                Need
                            </label>

                            <label style="margin-left:15px;">
                                <input type="radio" name="standardization" value="NoNeed">
                                No Need
                            </label>
                        </td>
                    </tr>
                </table>

                <div style="padding-top:10px;">
                    * Issue Effect Check Sheet in case of "Need".
                </div>
            </td>

            <!-- Right Side -->
            <td class="approval-panel">
                <table style="width:100%; border-collapse:collapse;">
                    <tr>
                        <th colspan="2">PM/TE</th>
                        <th colspan="2">PD</th>
                        <th colspan="2">QC</th>
                    </tr>

                    <tr>
                        <th>Section Mgr.</th>
                        <th>Dept. Mgr.</th>
                        <th>Process In-charge</th>
                        <th>Dept. Mgr.</th>
                        <th>QC In-charge</th>
                        <th>QC Mgr</th>
                    </tr>

                    <tr>
                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>

                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>

                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>

                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>

                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>

                        <td class="signature-box">
                            Time :
                            <input type="time" style="width:120px; text-align: center;">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

</div>

</asp:Content>
