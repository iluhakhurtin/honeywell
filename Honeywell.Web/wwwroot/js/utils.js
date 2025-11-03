//all global functions should be encapsulated in this object
var utils = {
    postJSON: function (data, url, successCallback) {
        $.ajax({
            url: url,
            data: JSON.stringify(data),
            type: 'POST',
            contentType: "application/json",
            dataType: "json",
            success: function (response, status, XmlHttpRequest) {
                if (successCallback)
                    successCallback(response);
            }
        });
    },

    postFormData: function (data, url, successCallback, errorCallback) {
        $.ajax({
            url: url,
            data: data,
            type: 'POST',
            contentType: false,
            processData: false,
            success: function (response, status, XmlHttpRequest) {
                if (successCallback)
                    successCallback(response);
            },
            error: function (response, status, errorThrown) {
                if (errorCallback)
                    errorCallback(response);
            },
        });
    },

    getData: function (data, url, successCallback) {
        $.ajax({
            url: url,
            type: 'GET',
            data: data,
            cache: false,
            success: function (response, status, XmlHttpRequest) {
                if (successCallback)
                    successCallback(response);
            }
        });
    },

    showMessage: function (msg) {
        alert(msg);
    }
};
