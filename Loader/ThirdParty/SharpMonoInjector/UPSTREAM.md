Source: https://github.com/warbler/SharpMonoInjector
Commit: 73566c1be1e8e1bb25ab60683557958368b2cd47
MIT licensed; see LICENSE. Local changes are documented here after review.

Local adaptation: x64-only app, minimal process access rights, pointer-width
module marshalling and exception slots, explicit UTF-8 terminators, correct
module-info sizing, native allocation release, remote-thread handle cleanup,
bounded waits that preserve still-running buffers, and Mono attach/detach
around calls. Runtime exception objects are not read using hardcoded layouts.
The app permits only the Gorilla Tag process and this project's F payload.
Constructor failure paths also release their opened process handles.
