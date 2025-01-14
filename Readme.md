# Kafka Protobuf Producer

## Generate C# data types from Protobuf definitions

    protoc --proto_path=./proto --csharp_out=./Data decimal_value.proto
    protoc --proto_path=./proto --csharp_out=./Data money.proto
    protoc --proto_path=./proto --csharp_out=./Data order_side.proto
    protoc --proto_path=./proto --csharp_out=./Data order.proto

## Notes on Protobuf enums

In proto3, the first value defined in an enum definition must have the value zero and should have the name UNSPECIFIED or UNKNOWN

This is because:

 - There must be a zero value, so that we can use 0 as a numeric default value.
 - The zero value needs to be the first element, for compatibility with the proto2 semantics where the first enum value is the default unless a different value is explicitly specified.

It is also recommended that this first, default value have no semantic meaning other than “this value was unspecified”.

