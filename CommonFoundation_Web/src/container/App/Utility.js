export const Resources = (fromLocal,fromBackend)=>{

    let common_en = {
        ...fromLocal.en.common,
        ...fromBackend.en.common,
    };
    let common_el = {
        ...fromLocal.el.common,
        ...fromBackend.el.common,
    };
    let common_es = {
        ...fromLocal.es.common,
        ...fromBackend.es.common,
    };
    
    return {
        en: {
            common: common_en,
        },
        el: {
            common: common_el,
        },
        es: {
            common: common_es,
        },
    };

}