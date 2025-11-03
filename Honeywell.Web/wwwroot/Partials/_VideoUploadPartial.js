function _VideoUploadPartial(elem, addVideoFilesApiUrl) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    this.addVideoFilesApiUrl = addVideoFilesApiUrl;
    
    // + Methods

    this.init = function () {
        this.form = this.elem.find("form");
        $(this.form).on("submit", this.onFormSubmit.bind(this));
    };

    this.onFormSubmit = function (event) {
        $(this).trigger("BeforeFileUpload");
        event.preventDefault();
        var filesElem = this.form.find("input[type='file']")[0];
        var files = filesElem.files;
        var formData = new FormData();
        for (let i = 0; i < files.length; i++) {
            formData.append("files", files[i]);
        }
        utils.postFormData(formData, this.addVideoFilesApiUrl,
            this.onUploadSuccess.bind(this),
            this.onUploadError.bind(this));
    };

    this.onUploadSuccess = function (e) {
        if (e.isSuccessStatusCode) {
            $(this).trigger("FileUploadSuccess");
        } else {
            $(this).trigger("FileUploadError", { message: e.reasonPhrase });
        }
    };

    this.onUploadError = function (e) {
        $(this).trigger("FileUploadError", { message: e.responseText });
    };

    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_VideoUploadPartial.prototype = new _BasePartial();