/**
 * The browser part of PhotoUploadAttribute. It examines the number and the size
 * of the selected files before the browser sends them.
 */
$.validator.addMethod("photoupload", function (value, element, params) {
  const files = Array.from(element.files ?? []);
  return files.length <= Number(params.maxfiles)
    && files.every(file => file.size <= Number(params.maxbytes));
});

$.validator.unobtrusive.adapters.add("photoupload", ["maxfiles", "maxbytes"], function (options) {
  options.rules.photoupload = options.params;
  options.messages.photoupload = options.message;
});
