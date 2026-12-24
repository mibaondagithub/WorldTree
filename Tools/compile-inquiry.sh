#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
home="$PWD/Builds/Dev/Inquiry"
src="$home/setup/llama.cpp-b13409"
libs="$home/setup/llama/llama-b13409"
xcrun --sdk macosx clang++ -isysroot "$(xcrun --sdk macosx --show-sdk-path)" -std=c++17 -O3 -Wno-deprecated-declarations -dynamiclib -arch arm64 -Wl,-install_name,@rpath/libInquiryModel.dylib \
 -I"$src/ggml/include" -I"$src/include" -I"$src/tools/mtmd" Tools/Native/InquiryModel.cpp \
 -L"$libs" -lmtmd -lllama -lggml -Wl,-rpath,@loader_path/setup/llama/llama-b13409 \
 -o "$home/libInquiryModel.dylib"
