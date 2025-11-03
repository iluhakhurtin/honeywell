function _VideoCataloguePartial(elem, videosUrl, videoApiUrl) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    this.videosUrl = videosUrl;
    this.videoApiUrl = videoApiUrl;

    // + Methods

    this.init = function () {
        var videoPlayerElem = this.elem.find(".video-player");
        this.uxVideoPlayer = new _VideoPlayerPartial(videoPlayerElem, this.videosUrl);

        var videoFilesListElem = this.elem.find(".video-files-list");
        this.uxVideoFilesList = new _VideoFilesListPartial(videoFilesListElem, this.videoApiUrl + "get");

        var navigationElem = this.elem.find(".navigation");
        this.uxNavigation = new _NavigationPartial(navigationElem);

        var videoUploadElem = this.elem.find(".video-upload");
        this.uxVideoUpload = new _VideoUploadPartial(videoUploadElem, this.videoApiUrl + "add");
        this.uxVideoUpload.show(false);

        var messageBarElem = this.elem.find(".message-bar");
        this.uxMessageBar = new _MessageBarPartial(messageBarElem);

        //Events subscription
        $(this.uxVideoFilesList).on("SelectedFileChanged", this.onSelectedFileChanged.bind(this));
        $(this.uxNavigation).on("CatalogueSelected", this.onCatalogueSelected.bind(this));
        $(this.uxNavigation).on("UploadSelected", this.onUploadSelected.bind(this));
        $(this.uxVideoUpload).on("BeforeFileUpoload", this.onBeforeFileUpload.bind(this));
        $(this.uxVideoUpload).on("FileUploadSuccess", this.onFileUploadSuccess.bind(this));
        $(this.uxVideoUpload).on("FileUploadError", this.onFileUploadError.bind(this));
    };

    this.onSelectedFileChanged = function (event, data) {
        this.uxVideoPlayer.showVideo(data.name);
    };

    this.onCatalogueSelected = function () {
        this.uxVideoPlayer.show(true);
        this.uxVideoFilesList.show(true);
        this.uxVideoUpload.show(false);
    };

    this.onUploadSelected = function () {
        this.uxVideoPlayer.show(false);
        this.uxVideoFilesList.show(false);
        this.uxVideoUpload.show(true);
    };

    this.onFileUploadSuccess = function () {
        this.uxMessageBar.clear();
        this.uxVideoFilesList.loadFilesList();
        this.onCatalogueSelected();
    };

    this.onFileUploadError = function (event, data) {
        this.uxMessageBar.showError(data.message);
    };

    this.onBeforeFileUpload = function (event, data) {
        this.uxMessageBar.clear();
    };
    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_VideoCataloguePartial.prototype = new _BasePartial();