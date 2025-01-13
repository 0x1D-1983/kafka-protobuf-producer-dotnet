#!/bin/bash

set -e

~/.nuget/packages/grpc.tools/2.69.0/tools/linux_x64/protoc \
    --proto_path=. \
    --csharp_out=.. \
    order.proto