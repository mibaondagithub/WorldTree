// Local inference only. The model cannot initiate I/O or dispatch a game action.
#include "llama.h"
#include "mtmd.h"
#include "mtmd-helper.h"
#include <algorithm>
#include <cmath>
#include <cstring>
#include <string>
#include <vector>
#include <memory>

namespace {
void silent(ggml_log_level,const char*,void*) {}
struct Engine {
    llama_model *weights=nullptr;
    llama_context *ctx=nullptr;
    mtmd_context *visual=nullptr;
    const llama_vocab *vocab=nullptr;
    std::string projector;
    bool gpu;
    ~Engine() {
        if(visual)mtmd_free(visual);
        if(ctx)llama_free(ctx);
        if(weights)llama_model_free(weights);
    }
    bool init(const char *model,const char *project,bool device) {
        gpu=device;
        projector=project;
        auto m=llama_model_default_params();
        m.n_gpu_layers=gpu?99:0;
        weights=llama_model_load_from_file(model,m);
        if(!weights)return false;
        vocab=llama_model_get_vocab(weights);
        auto c=llama_context_default_params();
        c.n_ctx=2048;c.n_batch=512;c.n_ubatch=512;c.n_threads=4;c.n_threads_batch=5;
        ctx=llama_init_from_model(weights,c);
        return ctx&&vocab;
    }
    int input(const std::string &sys,const std::string &question,const std::string &prefix,
              const unsigned char *rgb,int width,int height,int &tokens) {
        std::string prompt="<|im_start|>system\n"+sys+"<|im_end|>\n<|im_start|>user\n";
        if(rgb)prompt+=mtmd_default_marker();
        prompt+=question+"<|im_end|>\n<|im_start|>assistant\n"+prefix;
        if(rgb) {
            if(width<24||height<24||width>512||height>512)return -10;
            if(!visual) {
                auto p=mtmd_context_params_default();
                p.use_gpu=gpu;p.n_threads=4;p.print_timings=false;p.warmup=false;
                p.image_min_tokens=32;p.image_max_tokens=256;
                visual=mtmd_init_from_file(projector.c_str(),weights,p);
                if(!visual)return -11;
            }
            std::unique_ptr<mtmd_bitmap,decltype(&mtmd_bitmap_free)> bitmap(mtmd_bitmap_init(width,height,rgb),mtmd_bitmap_free);
            std::unique_ptr<mtmd_input_chunks,decltype(&mtmd_input_chunks_free)> chunks(mtmd_input_chunks_init(),mtmd_input_chunks_free);
            const mtmd_bitmap *b=bitmap.get();
            mtmd_input_text text{prompt.c_str(),prompt.size(),true,true};
            if(!b||!chunks||mtmd_tokenize(visual,chunks.get(),&text,&b,1))return -12;
            tokens=(int)mtmd_helper_get_n_tokens(chunks.get());
            llama_pos pos=0;
            if(tokens>1900 || mtmd_helper_eval_chunks(visual,ctx,chunks.get(),0,0,512,true,&pos))return -13;
        }else {
            std::vector<llama_token> ids(1900);
            tokens=llama_tokenize(vocab,prompt.data(),(int)prompt.size(),ids.data(),(int)ids.size(),true,true);
            if(tokens<=0)return -14;
            for(int i=0;i<tokens;i+=512)
                if(llama_decode(ctx,llama_batch_get_one(ids.data()+i,std::min(tokens-i,512))))return -15;
        }
        return 0;
    }
};
struct Clear {
    llama_context* ctx;
    ~Clear(){llama_memory_clear(llama_get_memory(ctx),true);}
};
}

extern "C" void *iq_open(const char *weights,const char *proj,int gpu) {
    llama_log_set(silent,nullptr);
    mtmd_helper_log_set(silent,nullptr);
    llama_backend_init();
    try{
        auto e=std::make_unique<Engine>();
        if(e->init(weights,proj,gpu!=0))return e.release();
    }catch(...){}
    return nullptr;
}
extern "C" void iq_close(void *raw) { delete static_cast<Engine*>(raw); }
extern "C" int iq_generate(void *raw,const char *sys,const char *q,const char *prefix,
                          const unsigned char *rgb,int w,int h,const char *letters,
                          int limit,char *out,int cap,int *usage,float *scores) {
    if(!raw||!sys||!q||!prefix||!letters||!out||!usage||limit<1||limit>128||
       std::strlen(letters)>26||std::strlen(q)>8192||std::strlen(sys)>4096)return -1;
    Engine &e=*static_cast<Engine*>(raw);
    Clear clear{e.ctx};
    try {
        usage[0]=usage[1]=0;
        int status=e.input(sys,q,prefix,rgb,w,h,usage[0]);
        if(status)return status;
        std::string result;
        for(int i=0;i<limit;i++) {
            const float *logits=llama_get_logits_ith(e.ctx,-1);
            if(!logits)return -2;
            if(*letters) {
                // Constrained one-token generation, in the given order. No lookup by question.
                int best=0;
                for(int j=0;letters[j];j++) {
                    llama_token id;
                    if(llama_tokenize(e.vocab,letters+j,1,&id,1,false,false)!=1||!std::isfinite(logits[id]))return -3;
                    scores[j]=logits[id];
                    if(scores[j]>scores[best])best=j;
                }
                result=letters[best];usage[1]++;break;
            }
            llama_token id=std::max_element(logits,logits+llama_vocab_n_tokens(e.vocab))-logits;
            if(!std::isfinite(logits[id]))return -4;
            usage[1]++;
            if(llama_vocab_is_eog(e.vocab,id))break;
            char piece[512];
            int n=llama_token_to_piece(e.vocab,id,piece,sizeof(piece),0,false);
            if(n<=0)return -5;
            result.append(piece,n);
            if(result.find("\n")!=std::string::npos || result.find("。")!=std::string::npos)break;
            if(i+1<limit && llama_decode(e.ctx,llama_batch_get_one(&id,1)))return -6;
        }
        if((int)result.size()>=cap)return -7;
        std::memcpy(out,result.c_str(),result.size()+1);
        return 0;
    }catch(...){return -8;}
}
