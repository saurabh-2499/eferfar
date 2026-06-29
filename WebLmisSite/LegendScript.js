//var uri = "http://127.0.0.1:8271/";

var uri = "https://localhost:8003/mfs100/";  //Secure
var uri = "http://localhost:8004/mfs100/";  //Non-Secure

var serverstatus = "false";

function DeviceInfo() {
	var res;	
	var SDKres;
	$.support.cors = true;
    
    $.ajax({
		type: "GET",
        async: false,
        crossDomain: true,
        url: uri + "apiinfo",
        contentType: "application/json; charset=utf-8",
		dataType: "json",
        processData: false,
        success: function (data) {
            serverstatus = "true";
			SDKres = JSON.parse(JSON.stringify(data));
        },
        error: function (jqXHR, ajaxOptions, thrownError) {
			serverstatus = getHttpError(jqXHR);
        },
    });
		
		if (serverstatus == "true"){
			res = {"ServerStatus":serverstatus,
				"IsScannerConnected": SDKres.IsScannerConnected,
				"Version": SDKres.Version,
				"SerialNumber": SDKres.SerialNumber,
				"Make": SDKres.Make,
				"Model": SDKres.Model,
				"IsFingerDetected" : SDKres.IsFingerDetected,
				"DeviceID" : SDKres.DeviceID
			};
		} else {
			res = {"ServerStatus":serverstatus};
		}
	
	
	return res;		
}
function Capture(inputdata) {
	var res;
	
	
		var SDKres = CommunicateBiometricSDK ("capture", JSON.stringify(inputdata));
		
		if (serverstatus == "true"){
			res = {"ServerStatus":serverstatus,
				"ErrorCode": SDKres.ErrorCode,
				"Feature": SDKres.ISOTemplate,
				"StringImage": SDKres.ISOImage,
				"NFIQValue": SDKres.NFIQ,
				"SessionID": SDKres.SessionID
			};
		} else {
			res = {"ServerStatus":serverstatus};
		}
	
	
	return res;		
}

function Execute(inputdata) {
	var res;
	
	
		var SDKres = CommunicateBiometricSDK ("execute", JSON.stringify(inputdata));
		
		if (serverstatus == "true"){
			res = {"ServerStatus":serverstatus,
				"ErrorCode": SDKres.ErrorCode
			};
		} else {
			res = {"ServerStatus":serverstatus};
		}
	
	
	return res;		
}

function CommunicateBiometricSDK(method, requestdata) {
    var res;
	
	$.support.cors = true;
    
    $.ajax({
		type: "POST",
        async: false,
        crossDomain: true,
        url: uri + method,
        contentType: "application/json; charset=utf-8",
		data: requestdata,
        dataType: "json",
        processData: false,
        success: function (data) {
            serverstatus = "true";
			res = JSON.parse(JSON.stringify(data));
        },
        error: function (jqXHR, ajaxOptions, thrownError) {
			serverstatus = getHttpError(jqXHR);
        },
    });
    return res;
}

function getHttpError(jqXHR) {
    var err = "Unhandled Exception";
    if (jqXHR.status === 0) {
        err = 'Service Unavailable';
    } else if (jqXHR.status == 404) {
        err = 'Requested page not found';
    } else if (jqXHR.status == 500) {
        err = 'Internal Server Error';
    } else if (thrownError === 'parsererror') {
        err = 'Requested JSON parse failed';
    } else if (thrownError === 'timeout') {
        err = 'Time out error';
    } else if (thrownError === 'abort') {
        err = 'Ajax request aborted';
    } else {
        err = 'Unhandled Error';
    }
    return err;
}