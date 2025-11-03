function _VideoFilesListPartial(elem, getVideoFilesApiUrl) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    //urls
    this.getVideoFilesApiUrl = getVideoFilesApiUrl;

    // + Methods

    this.init = function () {
        this.files = ko.observableArray([]);
        this.selectedFile = ko.observable({});
        this.loadFilesList();
        ko.applyBindings(this, this.elem[0]);
    };

    this.loadFilesList = function () {
        utils.getData(null, this.getVideoFilesApiUrl, this.onFilesListLoaded.bind(this));
    };

    this.onFilesListLoaded = function (filesList) {
        this.files(filesList);
    };

    this.onFileClicked = function (file) {
        this.selectedFile(file);
        $(this).trigger("SelectedFileChanged", file);
    };

    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_VideoFilesListPartial.prototype = new _BasePartial();