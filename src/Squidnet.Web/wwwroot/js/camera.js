/**
 * Lets the user take photos with the camera of the device and puts them in a file input.
 * The form then sends them in the same way as uploaded files.
 * It uses the _CameraButton and _CameraDialog partials. A camera needs HTTPS or localhost.
 */
(() => {
  const dialog = document.getElementById("cameraDialog");
  if (!dialog || !navigator.mediaDevices?.getUserMedia) {
    return;
  }

  const part = name => dialog.querySelector(`[data-camera="${name}"]`);
  const video = part("video");
  const canvas = part("canvas");
  const errorMessage = part("error");
  const captureButton = part("capture");
  const acceptButton = part("accept");
  const retakeButton = part("retake");
  const switchButton = part("switch");

  let input = null;
  let stream = null;
  let facingMode = "environment";
  // Each start or stop changes this number. A camera that opens too late has an old number, and stops.
  let session = 0;

  /** Shows or hides an element. */
  const show = (element, isVisible) => element.classList.toggle("d-none", !isVisible);

  /** Stops the camera, so that its light goes off. */
  function stopCamera() {
    session++;
    stream?.getTracks().forEach(track => track.stop());
    stream = null;
    video.srcObject = null;
    captureButton.disabled = true;
  }

  /** Shows the live camera view, or the photo that the user took. */
  function showPhoto(hasPhoto) {
    show(video, !hasPhoto);
    show(canvas, hasPhoto);
    show(captureButton, !hasPhoto);
    show(acceptButton, hasPhoto);
    show(retakeButton, hasPhoto);
    if (hasPhoto) {
      show(switchButton, false);
    }
  }

  /** Shows an error in the dialog. An empty text hides the error. */
  function showError(text) {
    errorMessage.textContent = text;
    show(errorMessage, text !== "");
  }

  /** Starts the camera. The browser asks the user for permission the first time. */
  async function startCamera() {
    stopCamera();
    showPhoto(false);
    showError("");
    const current = session;

    try {
      const newStream = await navigator.mediaDevices.getUserMedia({
        audio: false,
        video: { facingMode, width: { ideal: 1920 }, height: { ideal: 1440 } }
      });
      if (current !== session) {
        newStream.getTracks().forEach(track => track.stop());
        return;
      }

      stream = newStream;
      video.srcObject = stream;
      const devices = await navigator.mediaDevices.enumerateDevices();
      if (current === session) {
        show(switchButton, devices.filter(device => device.kind === "videoinput").length > 1);
      }
    } catch (error) {
      if (current === session) {
        showError(error.name === "NotAllowedError"
          ? "The browser does not have permission to use the camera. Permit the camera in the browser settings, or select a file."
          : "The camera is not available. Make sure that a different app does not use it, or select a file.");
      }
    }
  }

  /** Copies the current camera picture to the canvas and stops the camera. */
  function takePhoto() {
    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;
    canvas.getContext("2d").drawImage(video, 0, 0);
    stopCamera();
    showPhoto(true);
    acceptButton.focus();
  }

  /**
   * Puts the photo in the file input. An input for many files keeps its current files.
   * An input for one file gets the new photo only.
   */
  function acceptPhoto() {
    const target = input;
    canvas.toBlob(blob => {
      if (!blob) {
        showError("The browser could not save the photo. Try again.");
        return;
      }

      const files = new DataTransfer();
      if (target.multiple) {
        Array.from(target.files).forEach(file => files.items.add(file));
      }
      files.items.add(new File([blob], `camera-${Date.now()}.jpg`, { type: "image/jpeg" }));
      target.files = files.files;

      // This examines the number and the size of the files immediately.
      $(target).trigger("change").valid();
      bootstrap.Modal.getInstance(dialog)?.hide();
    }, "image/jpeg", 0.9);
  }

  captureButton.addEventListener("click", takePhoto);
  acceptButton.addEventListener("click", acceptPhoto);
  retakeButton.addEventListener("click", startCamera);
  switchButton.addEventListener("click", () => {
    facingMode = facingMode === "environment" ? "user" : "environment";
    startCamera();
  });
  video.addEventListener("loadeddata", () => { captureButton.disabled = false; });
  dialog.addEventListener("hide.bs.modal", stopCamera);

  document.querySelectorAll("[data-camera-input]").forEach(button => {
    show(button, true);
    button.addEventListener("click", () => {
      input = document.getElementById(button.dataset.cameraInput);
      bootstrap.Modal.getOrCreateInstance(dialog).show(button);
      startCamera();
    });
  });
})();
