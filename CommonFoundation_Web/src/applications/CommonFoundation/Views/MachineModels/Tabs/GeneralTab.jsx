import React, { useState, useRef, useEffect } from "react";
import Select from "react-select";
import classNames from "classnames";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { Col, Container, Row, Button, Modal, ModalBody } from "reactstrap";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { machineModelsActions } from "../../../Redux/Actions";
import AlertModal from "../../../../../shared/components/AlertModal/AlertModal";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper, CustomCheckbox } = allSharedComponents;

let imageToDelete;

const GeneralTab = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const imgRef = useRef();
  const [imageUrl, setImageUrl] = useState("");
  const [imageModal, setImageModal] = useState(false);
  const [alertModal, setAlertModal] = useState(false);
  const [selectedImages, setSelectedImages] = useState([]);
  const [selectedMachineFamily, setSelectedMachineFamily] = useState(null);

  const modalClass = classNames({
    "modal-dialog--colored": false,
    "modal-dialog--header": true,
  });

  const imageToggle = () => {
    setImageModal(!imageModal);
  };

  const alertToggle = () => {
    setAlertModal(!alertModal);
  };

  const deleteHandler = () => {
    alertToggle();
    props.deleteImage(imageToDelete);
  };

  const fileSelectedHandler = (event) => {
    const images = event.target.files;
    setSelectedImages(images);
  };

  const handleSubmit = (event, values) => {
    if (selectedMachineFamily === null) {
      return;
    }
    let dataToSend = {
      ...values,
      machineFamily: selectedMachineFamily,
      image: selectedImages,
    };
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextTab();
  };

  useEffect(() => {
    if (props.formState.image.length === 0) {
      imgRef.current.value = "";
    }
    setSelectedImages(props.formState.image);
    setSelectedMachineFamily(props.formState.machineFamily);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="machineModelForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                isRequired
                label="machine_models_name"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_name"
              >
                <AvField
                  required
                  type="text"
                  maxLength="50"
                  name="name"
                  className="input-height"
                  value={props.formState.name}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="machine_models_code"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_code"
              >
                <AvField
                  required
                  type="text"
                  maxLength="50"
                  name="code"
                  className="input-height"
                  value={props.formState.code}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="machine_families"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_machineFamilyId"
              >
                <Select
                  styles={CustomStyle}
                  name="machineFamilyId"
                  options={props.machineFamilies.allMachineFamilies}
                  value={selectedMachineFamily}
                  onChange={(e) => {
                    setSelectedMachineFamily(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className=""
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedMachineFamily ? selectedMachineFamily : [],
                      0
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedMachineFamily ? selectedMachineFamily : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              {!props.model.isActive ? (
                <FormInputWrapper
                  label="is_active"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_isActive"
                >
                  <CustomCheckbox
                    className="custom-control custom-checkbox z-index"
                    name="isActive"
                    id="isActive"
                    disabled={props.model.disabled}
                    value={props.model.isActive}
                  />
                </FormInputWrapper>
              ) : (
                <div className="col-md-6"></div>
              )}
              <FormInputWrapper
                label="machine_models_images"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_images"
              >
                <input
                  type="file"
                  id="img"
                  name="img"
                  accept="image/jpg,image/jpeg,image/png"
                  multiple="multiple"
                  ref={imgRef}
                  onChange={fileSelectedHandler}
                  style={{ border: "none" }}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <div className="col-md-6"></div>
              <div className="row pt-3 pb-3 ml-2 mr-0">
                {props.allImages.map((img, index) => {
                  return (
                    <div className="image-container mr-2" key={index}>
                      <aside className="dropzone__img center-image">
                        <img
                          src={img.url}
                          alt=""
                          width="100%"
                          height="100%"
                          className="image-display"
                        />
                        <Protect
                          itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                          itemName="btn_machineModelImageDelete"
                        >
                          <button
                            className="dropzone__img-delete mr-5 ml-5"
                            type="button"
                            disabled={props.model.disabled}
                            onClick={() => {
                              imageToDelete = img;
                              alertToggle();
                            }}
                          >
                            <i className="fas fa-times"></i>
                          </button>
                        </Protect>
                        <button
                          className="dropzone__img-delete"
                          type="button"
                          disabled={props.model.disabled}
                          onClick={() => {
                            setImageUrl(img.url);
                            setImageModal(true);
                          }}
                        >
                          <i className="fas fa-eye"></i>
                        </button>
                      </aside>
                    </div>
                  );
                })}
              </div>
            </div>
          </AvForm>
          <hr />
          <Button
            type="submit"
            color="success"
            form="machineModelForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
            onClick={() => addInvalidationProperty([], 0)}
          >
            <p>
              {t("next")} <ChevronRightIcon />
            </p>
          </Button>
        </Col>
      </Row>
      <Modal
        isOpen={imageModal}
        toggle={imageToggle}
        modalClassName={`${props.rtl}-support`}
        className={`modal-dialog--success ${modalClass}`}
        backdrop={"static"}
        keyboard={true}
        scrollable={false}
        size="md"
      >
        <div className="modal__header">
          <button
            className="lnr lnr-cross modal__close-btn"
            type="button"
            onClick={() => {
              imageToggle(false);
            }}
          />

          <h4 className="text-modal  modal__title">{t("image")}</h4>
        </div>

        <ModalBody className="center-image">
          <div className="view-image-container center-image mr-0">
            <img
              src={imageUrl}
              alt=""
              width="100%"
              height="100%"
              className="image-display"
            />
          </div>
        </ModalBody>
      </Modal>
      <AlertModal
        modal={alertModal}
        toggle={alertToggle}
        function={deleteHandler}
        message={t("delete_msg")}
      />
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  machineFamilies: state.machineFamilies,
  allImages: state.machineModels.allImages,
  formState: state.machineModels.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  deleteImage: (data) => dispatch(machineModelsActions.deleteImage(data)),
  setFormState: (data) => dispatch(machineModelsActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
