# Proto Clean Implementation Targets

- Setup gRPC support
  - Configure Backend to use gRPC server, HTTP/2 and NPFS
  - Configure Client to use gRPC stub 
  - Add test controls for gRPC stub

- Translate old api to Clean Architecture
  - Define models for Domain
  - Define core api for Application
  - Use Application api in Server

- Develop Client side
  - Add core controls for UI
  - Add bindings with gRPC server
  - ... 

- Develop Python API
  - Embedd Python using IronPython library on Client
  - Define api .py file
  - Research on small LSP for Python